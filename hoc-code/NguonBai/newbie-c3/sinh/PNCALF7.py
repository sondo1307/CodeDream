import json,random,subprocess,os
random.seed(49)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=['%d %d\n'%t for t in [(2,4),(0,0),(0,5),(5,0),(1,1),(1,100000),(2,10),(10,9),(100000,100000),(0,100000),(100000,1),(99999,77777),(3,30),(12345,54321),(2,100000)]]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNCALF7.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNCALF7.json','w'),indent=1)
print(len(out))
