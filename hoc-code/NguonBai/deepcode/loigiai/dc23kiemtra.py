mong_doi = int(input())
thuc_te = int(input())
if mong_doi == thuc_te:
    print("DAT")
else:
    print("CHUA DAT (lech " + str(abs(mong_doi - thuc_te)) + ")")
