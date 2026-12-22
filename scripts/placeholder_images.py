import os
from PIL import Image
import cv2

cards_path = "../AdmiralCode/Cards/"

#dict for cardnames
cards = {
    "Skill": {
        "Common": [],
        "Uncommon": [],
        "Rare": []
    },
    "Attack": {
        "Common": [],
        "Uncommon": [],
        "Rare": []
    },
    "Power": {
        "Common": [],
        "Uncommon": [],
        "Rare": []
    },
    "Status": {
        "Scurvy": []
    },
    "Token": {
        "Catch": [],
        "Treasure": []
    },
}

cardtype = "_"
rarity_or_kind = "_"

#walk through Cards directory
for root, dirs, files in os.walk(cards_path, topdown=False):

    #ignore basic
    if root.startswith("Basic", 21):
        continue

    #detect type/ rarity combination for dict keys
    if root.startswith("Status", 21):
        cardtype = "Status"
        rarity_or_kind = "Scurvy"

    elif root.startswith("Token", 21):
        cardtype = "Token"
        if root[27:32] == "Catch":
            rarity_or_kind = "Catch"
        else:
            rarity_or_kind = "Treasure"

    elif root.startswith("Common", 21):
        cardtype = root[28:]
        rarity_or_kind = "Common"

    elif root.startswith("Uncommon", 21):
        cardtype = root[30:]
        rarity_or_kind = "Uncommon"

    elif root.startswith("Rare", 21):
        cardtype = root[26:]
        rarity_or_kind = "Rare"

    #insert cardname into dict
    for file in files:
        if file.endswith(".cs") and file[:-3].isalpha() and file != "AdmiralCard.cs":
            cards[cardtype][rarity_or_kind].append(file[:-3])

#dict for filenames
image_filenames = {
    "Skill": {
        "Common": [],
        "Uncommon": [],
        "Rare": []
    },
    "Attack": {
        "Common": [],
        "Uncommon": [],
        "Rare": []
    },
    "Power": {
        "Common": [],
        "Uncommon": [],
        "Rare": []
    },
    "Status": {
        "Scurvy": []
    },
    "Token": {
        "Catch": [],
        "Treasure": []
    },
}

#iterate over card dict
for ctype, _ in cards.items():
    for crarity, cardlist in _.items():

        for card in cardlist:
            filename = ""
            #parse to path format; lowercase with underscores
            for i, char in enumerate(card):
                if i == 0 or char.islower():
                    filename += char.lower()
                else:
                    filename = filename + "_" + char.lower()
            #add extension
            filename += ".png"
            #insert into filename dict
            image_filenames[ctype][crarity].append(filename)


image_folder_paths = ["../Admiral/images/card_portraits/", "../Admiral/images/card_portraits/big/"]
placeholder_image_folder_path = "../Admiral/placeholder_images/"

#read placeholder images
common_skill_image = Image.open(placeholder_image_folder_path + "placeholder_skill_common.png", mode="r")
uncommon_skill_image = Image.open(placeholder_image_folder_path + "placeholder_skill_uncommon.png", mode="r")
rare_skill_image = Image.open(placeholder_image_folder_path + "placeholder_skill_rare.png", mode="r")
common_attack_image = Image.open(placeholder_image_folder_path + "placeholder_attack_common.png", mode="r")
uncommon_attack_image = Image.open(placeholder_image_folder_path + "placeholder_attack_uncommon.png", mode="r")
rare_attack_image = Image.open(placeholder_image_folder_path + "placeholder_attack_rare.png", mode="r")
common_power_image = Image.open(placeholder_image_folder_path + "placeholder_power_common.png", mode="r")
uncommon_power_image = Image.open(placeholder_image_folder_path + "placeholder_power_uncommon.png", mode="r")
rare_power_image = Image.open(placeholder_image_folder_path + "placeholder_power_rare.png", mode="r")
scurvy_status_image = Image.open(placeholder_image_folder_path + "placeholder_scurvy.png", mode="r")
token_catch_image = Image.open(placeholder_image_folder_path + "placeholder_token_catch.png", mode="r")
token_treasure_image = Image.open(placeholder_image_folder_path + "placeholder_token_treasure.png", mode="r")




# noinspection bad-argument-type
def apply_color_shader(image_path, hue, mult):
    image_in = cv2.imread(image_path)
    if image_in is None:
        raise FileNotFoundError(f"Could not find image in path {image_path}")
    image_hsv = cv2.cvtColor(image_in, cv2.COLOR_BGR2HSV)
    image_hsv[..., 0] = (image_hsv[..., 0] + hue * mult ) % 180
    image_out = cv2.cvtColor(image_hsv, cv2.COLOR_HSV2BGR)
    cv2.imwrite(image_path, image_out)


for root, dirs, files in os.walk(image_folder_paths[0], topdown=False):

    for ctype, rarity_dict in image_filenames.items():
        for crarity, filename_list in rarity_dict.items():

            if not filename_list:
                continue

            match ctype, crarity:
                case "Skill", "Common":
                    image = common_skill_image
                case "Skill", "Uncommon":
                    image = uncommon_skill_image
                case "Skill", "Rare":
                    image = rare_skill_image
                case "Attack", "Common":
                    image = common_attack_image
                case "Attack", "Uncommon":
                    image = uncommon_attack_image
                case "Attack", "Rare":
                    image = rare_power_image
                case "Power", "Common":
                    image = common_power_image
                case "Power", "Uncommon":
                    image = uncommon_power_image
                case "Power", "Rare":
                    image = rare_power_image
                case "Status", "Scurvy":
                    image = scurvy_status_image
                case "Token", "Catch":
                    image = token_catch_image
                case "Token", "Treasure":
                    image = token_treasure_image
                case _:
                    print(ctype, crarity, filename_list)
                    raise ValueError("eyo?")


            multiplier = 180 // len(filename_list)
            print(multiplier)

            for i, filename in enumerate(filename_list):
                if filename not in files:
                    print(f"saving {filename}")
                    image.save(image_folder_paths[0] + filename, "PNG")
                    image.save(image_folder_paths[1] + filename, "PNG")
                    print(f"applying color shader with final hue {i*multiplier}")
                    apply_color_shader(image_folder_paths[0] + filename, i, multiplier)
                    apply_color_shader(image_folder_paths[1] + filename, i, multiplier)