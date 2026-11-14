import json, random
random.seed(4)
T = ["code\n", "dream\n", "CODE DREAM\n", "abc xyz 123\n", "CoDeDrEaM\n", "cccooodddeee\n",
     "codedream codedream\n", "dreamdreamdream\n", "code code code drem\n", "Codedream!!@@ 2024 CODE Dream\n",
     "ddddeeeerrrraaaammmm co\n", "a\n"]
for L in [50, 200, 1000]:
    T.append("".join(random.choice("codreamCODREAM xyz1@") for _ in range(L)) + "\n")
print(json.dumps(T))
