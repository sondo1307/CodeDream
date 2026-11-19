// Cuộn khung lịch tuần tới cột hôm nay (ngay sau cột giờ dính bên trái) và tới gần giờ hiện tại.
// Khoảng không có hôm nay thì về ngày đầu.
export function cuonToiHomNay(khung, top) {
  if (!khung) return;
  khung.scrollTop = Math.max(0, top);
  const cot = khung.querySelector('.lich-dau .lich-homnay');
  if (!cot) {
    khung.scrollLeft = 0;
    return;
  }
  const cotGio = khung.querySelector('.lich-dau .lich-cot-gio');
  const lech = cot.getBoundingClientRect().left - khung.getBoundingClientRect().left - (cotGio ? cotGio.offsetWidth : 0);
  khung.scrollLeft += lech;
}
