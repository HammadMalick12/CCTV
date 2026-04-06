import sys
import cv2
import numpy as np
import os
from PIL import Image
from ultralytics import YOLO

# -------------------------------
# Step 1: Validate input arguments
# -------------------------------
if len(sys.argv) < 4:
    print("Error: Not enough arguments. Provide model path, image path, and confidence threshold.")
    sys.exit()


image_path = sys.argv[1]
model_path = sys.argv[2]
output_directory = sys.argv[3]
conf = float(sys.argv[4]) if len(sys.argv) > 3 else 0.25

# -------------------------------
# Step 2: Validate image path
# -------------------------------
if not os.path.exists(image_path):
    print(f"Error: The image file '{image_path}' does not exist.")
    sys.exit()

# -------------------------------
# Step 3: Load YOLOv8 model
# -------------------------------
try:
    model = YOLO(model_path)
except Exception as e:
    print(f"Error loading YOLOv8 model: {e}")
    sys.exit()

# -------------------------------
# Step 4: Run prediction
# -------------------------------
try:
    results = model.predict(source=image_path, conf=conf)
except Exception as e:
    print(f"Error during prediction: {e}")
    sys.exit()

# -------------------------------
# Step 5: Save result
# -------------------------------
# Define the output directory
os.makedirs(output_directory, exist_ok=True)  # Create directory if it doesn't exist

# Extract file name from the input path
output_image_name = os.path.basename(image_path)

# Combine directory and file name for saving
output_image_path = os.path.join(output_directory, output_image_name)

# Process first result (assuming one image)
if results:
    result = results[0]
    annotated_img = result.plot()
    Image.fromarray(annotated_img).save(output_image_path)
    # Construct the relative path
    relative_path = os.path.join("Documents", "ProcessedImg", output_image_name)
    
    # Replace single backslashes with double backslashes
    relative_path_double_backslashes = relative_path.replace("\\", "\\\\")
    
    # Print the relative path
    print(f"ImgPath:{relative_path_double_backslashes}")
    print("Detection completed: Alert found in the image.")
else:
    print("Detection completed: No alert found in the image.")
