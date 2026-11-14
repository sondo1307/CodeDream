import json, random
random.seed(42)
T = ["math\n", "python\n", "MATH PYTHON\n", "xyz 123 !!\n", "mathpython mathpython\n", "MaThPyThOn\n",
     "pythonpython\n", "m a t h p y t h o n\n", "math math math pyton\n", "123 @@ Math is fun, Python too!\n",
     "ppyytthhoonn ma\n", "h\n"]
for L in [50, 200, 1000]:
    T.append("".join(random.choice("mathpyonMATHPYON bz9#") for _ in range(L)) + "\n")
print(json.dumps(T))
