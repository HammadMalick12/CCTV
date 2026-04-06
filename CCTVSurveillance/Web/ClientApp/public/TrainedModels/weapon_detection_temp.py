import sys
import cv2
import numpy as np
import os
from PIL import Image
from ultralytics import YOLO

# -------------------------------
# Step 1: Validate input arguments
# Expected arguments:
# sys.argv[1] - image path
# sys.argv[2] - YOLOv11 model path
# sys.argv[3] - output directory for processed image
# sys.argv[4] - confidence threshold (optional)
# -------------------------------
if len(sys.argv) < 4:
    print("Error: Not enough arguments. Provide model path, image path, and confidence threshold.")
    sys.exit()

# -------------------------------
# Step 2: Read and parse arguments
# -------------------------------
image_path = sys.argv[1]
model_path = sys.argv[2]
output_directory = sys.argv[3]
conf = float(sys.argv[4]) if len(sys.argv) > 4 else 0.25  # Use user-defined confidence or default to 0.25

# -------------------------------
# Step 3: Validate image path exists
# -------------------------------
if not os.path.exists(image_path):
    print(f"Error: The image file '{image_path}' does not exist.")
    sys.exit()

# -------------------------------
# Step 4: Load YOLOv11 model
# -------------------------------
try:
    model = YOLO(model_path)
    model.model.names[0] = "weapon"   # rename internal class
except Exception as e:
    print(f"Error loading YOLOv11 model: {e}")
    sys.exit()

# -------------------------------
# Step 5: Run YOLOv11 prediction on image
# -------------------------------
try:
    results = model.predict(source=image_path, conf=conf)
except Exception as e:
    print(f"Error during prediction: {e}")
    sys.exit()

# -------------------------------
# Step 6: Prepare output directory and file name
# -------------------------------
os.makedirs(output_directory, exist_ok=True)  # Ensure output directory exists

# Get the file name from the image path
output_image_name = os.path.basename(image_path)

# Full path to save the processed image
output_image_path = os.path.join(output_directory, output_image_name)

# -------------------------------
# Step 7: Process prediction results
# -------------------------------
if results:
    result = results[0]  # Only process first result (single image)

    class_names = result.names        # Mapping of class IDs to labels (e.g., {0: 'person', 1: 'weapon'})
    boxes = result.boxes              # Detected objects and bounding boxes

    weapon_count = 0                  # Initialize weapon detection counter

    for box in boxes:
        class_id = int(box.cls[0].item())          # Extract class ID of detected object
        class_name = class_names[class_id]         # Map ID to class label
        if class_name.lower() == 'weapon':         # Case-insensitive check for 'weapon'
            weapon_count += 1

    if weapon_count > 0:
        # Plot annotated image with bounding boxes and saves
        annotated_img = result.plot()
        Image.fromarray(annotated_img).save(output_image_path)
        
        # Construct relative output path for referencing
        relative_path = os.path.join("Documents", "NVRAlerts", "WeaponDetection", output_image_name)

        relative_path_double_backslashes = relative_path.replace("\\", "\\\\")  # Ensure safe path on Windows
        
        # Output the image path and detection message
        print(f"ImgPath:{relative_path_double_backslashes}")
        print("Weapon(s) detected in the image.")
    else:
        print("No weapons detected in the image.")
else:
    print("No weapons detected in the image.")  