import json, random
random.seed(2406)
def tao(ds):
    return f"{len(ds)}\n" + " ".join(map(str, ds)) + "\n"
cap = [
    tao([0]),
    tao([7]),
    tao([3, 3]),
    tao([1, 2]),
    tao([2, 1]),
    tao([5, 5, 5, 5, 5]),
    tao([1, 2, 1, 2, 1, 2]),              # hoa, chon som nhat
    tao([1, 2, 3, 0, 1, 2, 3, 4]),         # doan sau dai hon
    tao([1, 2, 3, 4, 0, 1, 2, 3]),         # bang nhau? khong: 4 vs 4 -> som nhat
    tao([9, 1, 2, 3]),                     # doan o cuoi
    tao([1, 2, 2, 3, 4]),                  # bang nhau khong tinh tang
    tao(list(range(1000))),                # toan bo tang
    tao(list(range(1000, 0, -1))),         # toan bo giam
    tao([0] * 1000),
]
while len(cap) < 18:
    n = random.choice([10, 50, 300, 1000])
    ds = [random.randint(0, 20) for _ in range(n)]
    cap.append(tao(ds))
print(json.dumps(cap))
