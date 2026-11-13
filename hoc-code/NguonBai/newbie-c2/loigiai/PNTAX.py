x,y=map(int,input().split())
tn=x*1000-11000-4400*y  # nghin VND
br=[(5000,5,0),(10000,10,250000),(18000,15,750000),(32000,20,1650000),(52000,25,3250000),(80000,30,5850000),(None,35,9850000)]
if tn<=0:
    print(1,0)
else:
    for i,(lim,p,d) in enumerate(br):
        if lim is None or tn<=lim:
            print(i+1,tn*10*p-d);break
