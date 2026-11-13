import json,random,subprocess,os
random.seed(49)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=['%d %d\n'%t for t in [(2,4),(0,0),(0,10),(10,0),(1,1),(1,10),(10,10),(9,10),(2,10),(3,7),(10,9),(5,5),(7,10),(10,1),(6,8)]]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNCALF8.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNCALF8.json','w'),indent=1)
print(len(out))
