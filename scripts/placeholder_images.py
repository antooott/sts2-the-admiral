import os
from PIL import Image
import cv2

cards_path = "../AdmiralCode/Cards/"

cards = list()
for root, dirs, files in os.walk(cards_path, topdown=False):
    for file in files:
        if file.endswith(".cs") and file[:-3].isalpha() and file != "AdmiralCard.cs":
            cards.append(file[:-3])


image_filenames = list()
for card in cards:
    filename = ""
    for i, char in enumerate(card):
        if i == 0 or char.islower():
            filename += char.lower()
        else:
            filename = filename + "_" + char.lower()
    filename += ".png"
    image_filenames.append(filename)


image_folders = ["../Admiral/images/card_portraits/", "../Admiral/images/card_portraits/big/"]
placeholder_image_path = "../Admiral/images/card_portraits/placeholder_eri.png"
placeholder_image = Image.open(placeholder_image_path, mode="r")


def apply_color_shader(image_path, hue):
    image_in = cv2.imread(image_path)
    if image_in is None:
        raise FileNotFoundError(f"Could not find image in path {image_path}")
    # print(type(image), image.shape, image.dtype)
    image_hsv = cv2.cvtColor(image_in, cv2.COLOR_BGR2HSV)
    image_hsv[..., 0] = (image_hsv[..., 0] + 2 * hue ) % 180
    image_out = cv2.cvtColor(image_hsv, cv2.COLOR_HSV2BGR)
    cv2.imwrite(image_path, image_out)


for root, dirs, files in os.walk(image_folders[0], topdown=False):
    for i, filename in enumerate(image_filenames):
        if filename not in files:
            placeholder_image.save(image_folders[0] + filename, "PNG")
            placeholder_image.save(image_folders[1] + filename, "PNG")
            apply_color_shader(image_folders[0] + filename, i)
            apply_color_shader(image_folders[1] + filename, i)