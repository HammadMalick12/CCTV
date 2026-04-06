import sys
import cv2
import numpy as np
import os
from PIL import Image
from ultralytics import YOLO

# -------------------------------
# Step 1: Validate input arguments
# -------------------------------
# Expecting at least 4 arguments:
#   sys.argv[1] -> image_path (Path to the input image)
#   sys.argv[2] -> model_path (Path to the YOLOv11 model)
#   sys.argv[3] -> output_directory (Directory to save the result image)
#   sys.argv[4] -> conf (Optional: confidence threshold for detection, default = 0.25)
#   sys.argv[5] -> people_count (Optional: threshold for crowd detection, default = 5)
if len(sys.argv) < 4:
    print("Error: Not enough arguments. Provide model path, image path, and confidence threshold.")
    sys.exit()

# -------------------------------
# Step 2: Read and assign input arguments
# -------------------------------
image_path = sys.argv[1]
model_path = sys.argv[2]
output_directory = sys.argv[3]
conf = float(sys.argv[4]) if len(sys.argv) > 3 else 0.25  # Confidence threshold
people_count = float(sys.argv[5]) if len(sys.argv) > 5 else 5  # Crowd threshold

# -------------------------------
# Step 3: Validate image file existence
# -------------------------------
if not os.path.exists(image_path):
    print(f"Error: The image file '{image_path}' does not exist.")
    sys.exit()

# -------------------------------
# Step 4: Load YOLOv11 model
# -------------------------------
try:
    model = YOLO(model_path)  # Load YOLOv11 model from given path
    model.model.names[0] = "crowd"   # rename internal class
except Exception as e:
    print(f"Error loading YOLOv11 model: {e}")
    sys.exit()

# -------------------------------
# Step 5: Run prediction on the image
# -------------------------------
try:
    results = model.predict(source=image_path, conf=conf)  # Perform object detection
except Exception as e:
    print(f"Error during prediction: {e}")
    sys.exit()

# -------------------------------
# Step 6: Prepare to save the result
# -------------------------------
os.makedirs(output_directory, exist_ok=True)  # Ensure output directory exists

# Extract image filename
output_image_name = os.path.basename(image_path)

# Define full output path for annotated image
output_image_path = os.path.join(output_directory, output_image_name)

# -------------------------------
# Step 7: Process the detection results
# -------------------------------
if results:
    result = results[0]  # Process the first result (single image case)

    class_names = result.names  # Dictionary mapping class indices to class names
    boxes = result.boxes        # List of detected bounding boxes

    # Count how many people were detected in the image
    _count = 0
    for box in boxes:
        class_id = int(box.cls[0].item())        # Get class index from the box
        class_name = class_names[class_id]       # Map class index to class name
        if class_name.lower() == 'crowd':       # Check for 'person' class
            _count += 1                          # Increment count for each person detected

    # -------------------------------
    # Step 8: Check if crowd exceeds threshold
    # -------------------------------
    if _count > people_count:
        # Annotate the image with bounding boxes
        annotated_img = result.plot()

        # Save the annotated image
        Image.fromarray(annotated_img).save(output_image_path)

        # Build relative path for reference/logging (e.g., in web app)
        relative_path = os.path.join("Documents", "NVRAlerts", "CrowdDetection", output_image_name)

        # Replace backslashes with double backslashes for Windows compatibility
        relative_path_double_backslashes = relative_path.replace("\\", "\\\\")

        # Print relative path and detection status
        print(f"ImgPath:{relative_path_double_backslashes}")
        print("Crowd detected in the image.")
    else:
        # Crowd count is within normal range
        print("No crowd detected in the image.")
else:
    # No detection result returned from the model
    print("No crowd detected in the image.")
