import json,random,subprocess,os
random.seed(63)
D=os.path.dirname(os.path.abspath(__file__))+'/..'

ins=[s+'\n' for s in ['0','1','10','101','1000','11111111','1'*30,'1'+'0'*29,'10'*15,'0'*30,'00101',''.join(random.choice('01') for _ in range(30)),''.join(random.choice('01') for _ in range(20)),'1'+''.join(random.choice('01') for _ in range(29)),'110']]
out=[]
for i in ins:
    o=subprocess.run(['python3',D+'/loigiai/PNDECIMAL.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNDECIMAL.json','w'),indent=1)
print(len(out))
