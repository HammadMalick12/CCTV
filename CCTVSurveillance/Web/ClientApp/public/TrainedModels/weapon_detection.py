import cv2
import numpy as np
import sys
import os
from ultralytics import YOLO

# -------------------------------
# Step 1: Validate input argument
# -------------------------------
if len(sys.argv) < 4:
    print("Error: Not enough arguments. Provide image path, model path, and output directory.")
    sys.exit()

image_path = sys.argv[1]
model_path = sys.argv[2]
output_directory = sys.argv[3]

# -------------------------------
# Step 2: Validate image path
# -------------------------------
if not os.path.exists(image_path):
    print(f"Error: The image file '{image_path}' does not exist.")
    sys.exit()

# Load YOLOv8 model
try:
    model = YOLO(model_path)  # Load the YOLOv8 model
except Exception as e:
    print(f"Error loading YOLOv8 model: {e}")
    sys.exit()

# Load the image
img = cv2.imread(image_path)
if img is None:
    print(f"Error: Unable to load the image from '{image_path}'. Please check the file path and integrity.")
    sys.exit()

# Perform detection
results = model(img)

# Parse detection results
boxes = []
confidences = []
class_ids = []
classes = ["weapon"]
colors = np.random.uniform(0, 255, size=(len(classes), 3))

for result in results:
    for box in result.boxes:
        xyxy = box.xyxy[0].cpu().numpy().astype(int)  # Bounding box (x1, y1, x2, y2)
        conf = float(box.conf.cpu().numpy())  # Confidence score as float
        cls = int(box.cls.cpu().numpy())  # Class ID

        # Only process detections with confidence > 0.5
        if conf > 0.5:
            x1, y1, x2, y2 = xyxy
            w, h = x2 - x1, y2 - y1
            boxes.append([x1, y1, w, h])
            confidences.append(conf)  # Append as float
            class_ids.append(cls)

# Non-Maximum Suppression to refine detections
indexes = cv2.dnn.NMSBoxes(boxes, confidences, 0.5, 0.4)


# Draw bounding boxes on the image
font = cv2.FONT_HERSHEY_PLAIN
for i in range(len(boxes)):
    if i in indexes:
        x, y, w, h = boxes[i]
        label = str(classes[class_ids[i]])
        color = colors[class_ids[i]]
        cv2.rectangle(img, (x, y), (x + w, y + h), color, 2)
        cv2.putText(img, f"{label} {confidences[i]:.2f}", (x, y - 10), font, 2, color, 2)

# Define the output directory
os.makedirs(output_directory, exist_ok=True)  # Create directory if it doesn't exist

# Extract file name from the input path
output_image_name = os.path.basename(image_path)

# Combine directory and file name for saving
output_image_path = os.path.join(output_directory, output_image_name)

# Perform Non-Maximum Suppression (NMS) to refine detections
indexes = cv2.dnn.NMSBoxes(boxes, confidences, 0.5, 0.4)

# Save image and print path only if weapons are detected
if len(indexes) > 0:
    # Save the image with bounding boxes
    cv2.imwrite(output_image_path, img)
    
    # Construct the relative path
    relative_path = os.path.join("Documents", "ProcessedImg", output_image_name)
    
    # Replace single backslashes with double backslashes
    relative_path_double_backslashes = relative_path.replace("\\", "\\\\")
    
    # Print the relative path
    print(f"ImgPath:{relative_path_double_backslashes}")
    print("Weapon(s) detected in the image.")
else:    
    print("No weapons detected in the image.")

