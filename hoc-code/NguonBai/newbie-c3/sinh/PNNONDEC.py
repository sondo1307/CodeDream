import json,random,subprocess,os
random.seed(56)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=[s+'\n' for s in ['1','22458','21','11111','123456789','1000000000000000000','999999999999999999','112233445566778899','112233445566778898','13579','97531','1234567890','5','11112','122222222222222223']]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNNONDEC.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNNONDEC.json','w'),indent=1)
print(len(out))
