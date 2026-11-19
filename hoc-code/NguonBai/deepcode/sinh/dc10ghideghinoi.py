import json
pairs = [
    ("a", "Hoc Python"), ("w", "Hoc Python"),
    ("a", "Dong cu"), ("w", "Dong cu"),
    ("a", "x"), ("w", "x"),
    ("a", "Hom nay toi hoc ghi tep va doc tep"),
    ("w", "Hom nay toi hoc ghi tep va doc tep"),
    ("a", "123 456"), ("w", "2024"),
    ("a", "Dong moi so 2"), ("w", "Xoa het va viet lai"),
    ("a", "DONG MOI"), ("w", "dong moi"),
    ("a", "Mode w xoa, mode a noi them!"),
    ("w", "Ghi de: noi dung cu bien mat."),
]
print(json.dumps([f"{m}\n{t}\n" for m, t in pairs]))
