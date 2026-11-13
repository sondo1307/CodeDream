import sys, heapq
def main():
    cnt={}; h=[]; size=0
    for line in sys.stdin.read().split():
        if line[0]=='+':
            if size<15000:
                v=int(line[1:]); size+=1
                if v in cnt and cnt[v]>0: cnt[v]+=1
                else: cnt[v]=1; heapq.heappush(h,-v)
        else:
            if size>0:
                v=-heapq.heappop(h); size-=cnt[v]; cnt[v]=0
    res=[]
    for v in sorted((-x for x in h),reverse=True):
        res.extend([str(v)]*cnt[v])
    sys.stdout.write(str(size)+'\n'+''.join(r+'\n' for r in res))
main()
