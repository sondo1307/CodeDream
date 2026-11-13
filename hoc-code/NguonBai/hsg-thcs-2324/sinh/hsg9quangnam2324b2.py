import random,json
random.seed(317);T=[]
def t(a): T.append(f"{len(a)}\n"+" ".join(map(str,a))+"\n")
t([1]);t([1,2,3,4,5,6,7,8,9,10]);t([1000,999,997,720,512]);t([10**9,999999937,735134400,2**29,3**18])
t([random.randint(1,1000) for _ in range(100)]);t([random.randint(1,1000) for _ in range(10**4)])
t([random.randint(1,10**9) for _ in range(50)]);t([999999937]*10**4);t([random.randint(1,10**9) for _ in range(10**4)])
t([random.choice([999999937,999966000289,735134400,1]) if False else random.choice([999999937,735134400,1,2,10**9]) for _ in range(10**4)])
t([31607*31627]*100+[46349*21577]*100);t([random.randint(1,10**5) for _ in range(10**4)])
t([random.randint(10**8,10**9) for _ in range(5000)]);t([1]*100);t([2*499999993, 4*249999997, 31991*31193])
print(json.dumps(T))
