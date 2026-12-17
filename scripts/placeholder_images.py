import os
from PIL import Image
import cv2

cards_path = "../AdmiralCode/Cards/"

cards = {
    "Skill": [],
    "Attack": [],
    "Power": [],
    "Scurvy": [],
    "Token": []
}

for root, dirs, files in os.walk(cards_path, topdown=False):
    match root[-3:]:
        case "ill":
            cardtype = "Skill"
        case "ack":
            cardtype = "Attack"
        case "wer":
            cardtype = "Power"
        case "tus":
            cardtype = "Scurvy"
        case _:
            cardtype = "Token"
    
    for file in files:    
        if file.endswith(".cs") and file[:-3].isalpha() and file != "AdmiralCard.cs":
            cards[cardtype].append(file[:-3])


image_filenames = {
    "Skill": [],
    "Attack": [],
    "Power": [],
    "Scurvy": [],
    "Token": []
}
for cardtype, cardlist in cards.items():
    for card in cardlist:
        filename = ""
        for i, char in enumerate(card):
            if i == 0 or char.islower():
                filename += char.lower()
            else:
                filename = filename + "_" + char.lower()
        filename += ".png"
        image_filenames[cardtype].append(filename)


image_folders = ["../Admiral/images/card_portraits/", "../Admiral/images/card_portraits/big/"]

placeholder_skill_image_path = "../Admiral/placeholder_images/placeholder_skill.png"
placeholder_skill_image = Image.open(placeholder_skill_image_path, mode="r")
placeholder_attack_image_path = "../Admiral/placeholder_images/placeholder_attack.png"
placeholder_attack_image = Image.open(placeholder_attack_image_path, mode="r")
placeholder_power_image_path = "../Admiral/placeholder_images/placeholder_power.png"
placeholder_power_image = Image.open(placeholder_power_image_path, mode="r")
placeholder_scurvy_path = "../Admiral/placeholder_images/placeholder_scurvy.png"
placeholder_scurvy_image = Image.open(placeholder_scurvy_path, mode="r")
placeholder_token_image_path = "../Admiral/placeholder_images/placeholder_token.png"
placeholder_token_image = Image.open(placeholder_token_image_path, mode="r")


def apply_color_shader(image_path, hue, mult):
    image_in = cv2.imread(image_path)
    if image_in is None:
        raise FileNotFoundError(f"Could not find image in path {image_path}")
    # print(type(image), image.shape, image.dtype)
    image_hsv = cv2.cvtColor(image_in, cv2.COLOR_BGR2HSV)
    image_hsv[..., 0] = (image_hsv[..., 0] + hue * mult ) % 180
    image_out = cv2.cvtColor(image_hsv, cv2.COLOR_HSV2BGR)
    cv2.imwrite(image_path, image_out)


for root, dirs, files in os.walk(image_folders[0], topdown=False):

    for cardtype, filenamelist in image_filenames.items():

        match cardtype:
            case "Skill":
                image = placeholder_skill_image
            case "Attack":
                image = placeholder_attack_image
            case "Power":
                image = placeholder_power_image
            case "Scurvy":
                image = placeholder_scurvy_image
            case "Token":
                image = placeholder_token_image
            case _:
                raise ValueError("eyo?")

        mult = 180 // len(filenamelist)
        print(mult)

        for i, filename in enumerate(filenamelist):

            if filename not in files:
                print(f"saving {filename}")
                image.save(image_folders[0] + filename, "PNG")
                image.save(image_folders[1] + filename, "PNG")
                print(f"applying color shader with final hue {i*mult}")
                apply_color_shader(image_folders[0] + filename, i, mult)
                apply_color_shader(image_folders[1] + filename, i, mult)