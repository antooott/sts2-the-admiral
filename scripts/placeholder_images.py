import os
from PIL import Image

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


for root, dirs, files in os.walk(image_folders[0], topdown=False):
    for filename in image_filenames:
        if filename not in files:
            placeholder_image.save(image_folders[0] + filename, "PNG")
            placeholder_image.save(image_folders[1] + filename, "PNG")


