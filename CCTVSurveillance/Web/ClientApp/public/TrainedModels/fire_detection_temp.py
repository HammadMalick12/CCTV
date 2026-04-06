import sys
import cv2
import numpy as np
import os
from PIL import Image
from ultralytics import YOLO

# -------------------------------
# Step 1: Validate input arguments
# Requires at least 4 arguments:
#   sys.argv[1] - image path
#   sys.argv[2] - YOLOv11 model path
#   sys.argv[3] - output directory path
#   sys.argv[4] - confidence threshold (optional, defaults to 0.25)
# -------------------------------
if len(sys.argv) < 4:
    print("Error: Not enough arguments. Provide model path, image path, and confidence threshold.")
    sys.exit()

# -------------------------------
# Step 2: Read command-line arguments
# -------------------------------
image_path = sys.argv[1]
model_path = sys.argv[2]
output_directory = sys.argv[3]
conf = float(sys.argv[4]) if len(sys.argv) > 4 else 0.25  # Use provided confidence or default to 0.25

# -------------------------------
# Step 3: Check if the input image exists
# -------------------------------
if not os.path.exists(image_path):
    print(f"Error: The image file '{image_path}' does not exist.")
    sys.exit()

# -------------------------------
# Step 4: Load the YOLOv11 model
# -------------------------------
try:
    model = YOLO(model_path)
    model.model.names[0] = "fire"   # rename internal class
except Exception as e:
    print(f"Error loading YOLOv11 model: {e}")
    sys.exit()

# -------------------------------
# Step 5: Run the model prediction on the image
# -------------------------------
try:
    results = model.predict(source=image_path, conf=conf)
except Exception as e:
    print(f"Error during prediction: {e}")
    sys.exit()

# -------------------------------
# Step 6: Prepare to save the output image
# -------------------------------
os.makedirs(output_directory, exist_ok=True)  # Create output directory if it doesn't exist

# Extract the image file name from the full path
output_image_name = os.path.basename(image_path)

# Create the full output path where the annotated image will be saved
output_image_path = os.path.join(output_directory, output_image_name)

# -------------------------------
# Step 7: Process detection results
# -------------------------------
if results:
    result = results[0]  # Use the first result (assuming single image input)

    class_names = result.names  # Dictionary mapping class indices to class labels
    boxes = result.boxes        # List of detected object bounding boxes

    fire_count = 0  # Counter for detected 'fire' objects

    for box in boxes:
        class_id = int(box.cls[0].item())   # Get the class index of detected object
        class_name = class_names[class_id]  # Get the class label (e.g., 'fire')

        if class_name.lower() == 'fire':    # Check if the class label is 'fire'
            fire_count += 1

    # If fire is detected in the image
    if fire_count > 0:
        # Annotate the image with bounding boxes and labels
        annotated_img = result.plot()

        # Save the annotated image
        Image.fromarray(annotated_img).save(output_image_path)

        # Build a relative output path (e.g., for display or logging)
        relative_path = os.path.join("Documents", "NVRAlerts", "FireDetection", output_image_name)

        # Escape backslashes for Windows compatibility in logs
        relative_path_double_backslashes = relative_path.replace("\\", "\\\\")

        # Output the relative path and detection result
        print(f"ImgPath:{relative_path_double_backslashes}")
        print("Fire detected in the image.")
    else:
        print("No fire detected in the image.")
else:
    # No detections found in the image at all
    print("No fire detected in the image.")
