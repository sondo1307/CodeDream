"use client";

interface MucPhat {
  hanh_vi: string;
  phat: string;
}
interface QuyDinh {
  stt: number;
  tieu_de: string;
  ghi_chu?: string;
  muc?: MucPhat[];
  phat_chung?: string; // quy định chỉ 1 mức phạt
}

const NOI_QUY: QuyDinh[] = [
  {
    stt: 1,
    tieu_de: "Quy định về việc lên lớp muộn",
    ghi_chu:
      "Xin lên lớp muộn trước tối thiểu 2 tiếng. Nếu lên lớp muộn thì Giáo viên phải dạy bù đúng số phút lên muộn.",
    muc: [
      { hanh_vi: "Lên lớp muộn từ 11 – 20 phút", phat: "Trừ 25% ca học" },
      { hanh_vi: "Lên lớp muộn từ 21 – 30 phút", phat: "Trừ 50% ca học" },
      { hanh_vi: "Lên lớp muộn trên 30 phút", phat: "Trừ 100% ca học (không tính lương)" },
      { hanh_vi: "Không lên lớp", phat: "500.000đ/lần" },
      {
        hanh_vi:
          "Lên lớp muộn do hỏng xe, tai nạn, sự cố bất khả kháng (có minh chứng hình ảnh/video và vị trí, gửi vào nhóm Giám sát ngay lúc xảy ra vấn đề)",
        phat: "Không phạt",
      },
    ],
  },
  {
    stt: 2,
    tieu_de: "Quy định xin nghỉ, dạy thay",
    ghi_chu:
      "Xin nghỉ trước 3 ngày, chủ động nhờ người dạy thay hoặc Trung tâm xếp người dạy thay.",
    muc: [
      { hanh_vi: "Xin nghỉ sau thời gian quy định và không nhờ được người dạy thay.", phat: "300.000đ/lần" },
      { hanh_vi: "Nhờ người dạy thay nhưng không báo lại Trung tâm.", phat: "50.000đ/lần" },
    ],
  },
  {
    stt: 3,
    tieu_de: "Quy định trang phục",
    ghi_chu: "Quần dài + áo đồng phục trung tâm + giày hoặc dép quai hậu.",
    muc: [{ hanh_vi: "Mặc sai trang phục quy định.", phat: "50.000đ/lần" }],
  },
  {
    stt: 4,
    tieu_de: "Quy định về điểm danh học sinh",
    ghi_chu:
      "Giáo viên thông báo tình hình có mặt/vắng mặt của HS + chụp ảnh báo cáo trên nhóm Zalo lớp. Điểm danh đầy đủ HS trên hệ thống của Trung tâm trước khi buổi học kết thúc.",
    muc: [
      {
        hanh_vi: "Điểm danh thiếu/thừa học sinh, không điểm danh hoặc điểm danh muộn trên hệ thống và nhóm Zalo lớp.",
        phat: "50.000đ/lần",
      },
      { hanh_vi: "Không chụp ảnh lớp học gửi nhóm Zalo lớp (theo quy trình vận hành lớp học).", phat: "50.000đ/lần" },
    ],
  },
  {
    stt: 5,
    tieu_de: "Quy định gửi đánh giá sau buổi học",
    ghi_chu:
      "Hạn chót gửi đánh giá: trong vòng 12 tiếng sau buổi học. Đánh giá theo mẫu có sẵn của trung tâm và gửi Nhóm Zalo lớp/Sale/CSKH (theo quy trình vận hành lớp học).",
    muc: [
      { hanh_vi: "Gửi đánh giá muộn", phat: "50.000đ/ngày chậm" },
      { hanh_vi: "Gửi đánh giá sai sự thật, sai quy định, sơ sài, hoặc thiếu học sinh.", phat: "50.000đ/lần" },
    ],
  },
  {
    stt: 6,
    tieu_de: "Quy định về quản lý lớp học",
    ghi_chu: "Theo quy trình vận hành lớp học.",
    muc: [
      { hanh_vi: "HS làm việc riêng, chơi game trong lớp.", phat: "Trừ 50% ca học" },
      { hanh_vi: "HS/GV ăn đồ ăn có mùi trong phòng học.", phat: "50.000đ/lần" },
      { hanh_vi: "Không dọn rác trong phòng học.", phat: "50.000đ/lần" },
      { hanh_vi: "Không tắt các thiết bị (đèn, quạt, điều hoà,...) trước khi ra về.", phat: "200.000đ/lần" },
    ],
  },
  {
    stt: 7,
    tieu_de: "Quy định quản lý thiết bị, học liệu, đồ dùng",
    ghi_chu:
      "GV ghi đầy đủ thông tin vào Sổ Quản lý mượn/trả, Sổ theo dõi phát sách/học liệu; chụp ảnh bìa sổ và đồ lên nhóm Zalo Giám sát để ghi nhận. Sau ca dạy, GV trả về đúng vị trí ban đầu, ký xác nhận \"Đã trả\" vào sổ và chụp ảnh ghi nhận.",
    muc: [
      { hanh_vi: "Mượn/phát đồ nhưng không ghi sổ.", phat: "20.000đ/lần" },
      { hanh_vi: "Mượn/phát đồ nhưng không chụp ảnh ghi nhận.", phat: "10.000đ/lần" },
      { hanh_vi: "Ký sổ sai hoặc thiếu thông tin.", phat: "20.000đ/lần" },
      { hanh_vi: "Không trả đồ / trả đồ sai vị trí.", phat: "20.000đ/lần" },
      { hanh_vi: "Làm thất lạc thiết bị, học liệu.", phat: "100% giá trị đồ" },
    ],
  },
  { stt: 8, tieu_de: "Dạy sai Phân phối chương trình.", phat_chung: "Trừ 100% ca học" },
  { stt: 9, tieu_de: "Vi phạm nội quy sử dụng CDOJ.", phat_chung: "50.000đ/lỗi" },
];

export default function NoiQuyPage() {
  return (
    <div className="mx-auto max-w-4xl">
      <h1 className="mb-1 text-xl font-bold text-slate-800">Nội quy & Quy trình</h1>
      <p className="mb-5 text-sm text-slate-500">
        Quy định & mức phạt áp dụng cho giáo viên khi vận hành lớp học.
      </p>

      <div className="space-y-4">
        {NOI_QUY.map((q) => (
          <div key={q.stt} className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
            <div className="flex items-start gap-3">
              <div className="flex h-7 w-7 shrink-0 items-center justify-center rounded-full bg-brand text-sm font-bold text-white">
                {q.stt}
              </div>
              <div className="min-w-0 flex-1">
                <h3 className="font-semibold text-slate-800">{q.tieu_de}</h3>
                {q.ghi_chu && <p className="mt-1 text-sm text-slate-500">{q.ghi_chu}</p>}

                {q.phat_chung && (
                  <div className="mt-2 inline-block rounded-lg bg-red-50 px-3 py-1 text-sm font-semibold text-red-600">
                    {q.phat_chung}
                  </div>
                )}

                {q.muc && (
                  <div className="mt-3 overflow-hidden rounded-lg border border-slate-200">
                    <table className="w-full text-sm">
                      <thead className="bg-slate-50 text-left text-xs uppercase tracking-wide text-slate-500">
                        <tr>
                          <th className="px-3 py-2 font-semibold">Hành vi vi phạm</th>
                          <th className="w-48 px-3 py-2 font-semibold">Mức phạt</th>
                        </tr>
                      </thead>
                      <tbody className="divide-y divide-slate-100">
                        {q.muc.map((m, i) => (
                          <tr key={i}>
                            <td className="px-3 py-2 text-slate-700">{m.hanh_vi}</td>
                            <td className="px-3 py-2 font-medium text-red-600">{m.phat}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                )}
              </div>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}
