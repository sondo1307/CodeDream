"""Sinh CSDL rong (dung cho bai DDL / thiet ke): trong.sql va trong_an1.sql (giong het)."""
import os
OUT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
for ten in ('trong', 'trong_an1'):
    with open(os.path.join(OUT, ten + '.sql'), 'w', encoding='utf-8') as f:
        f.write('-- CSDL trong\n')
    print('da ghi', ten + '.sql')
