# Enemy separation

Chaser, Shooter và Deployer dùng chung quy tắc tách khoảng cách để giảm dồn cụm khi đuổi hoặc bay vòng quanh người chơi.

## Bật và tắt trong Inspector

Mở prefab hoặc instance của enemy, tìm mục **Separation**, rồi chỉnh **Participate In Separation**. Ba prefab gốc được bật sẵn. Enemy tắt mục này dùng vận tốc gốc và được bỏ qua khi các enemy khác tìm hàng xóm. Cấu hình collider và va chạm vật lý vẫn do Unity quản lý.

## Cách tính

- BaseEnemy theo dõi enemy đang hoạt động. Mỗi enemy cập nhật danh sách hàng xóm sau 0,1 giây, lệch lịch theo ID khi bật, và dùng lại danh sách để giảm cấp phát. Khi tắt, enemy rời danh sách và xóa bộ đệm.
- Khoảng cách an toàn giữa hai tâm bằng tổng bán kính collider trong tọa độ thế giới cộng 0,5 đơn vị. Vùng tìm hàng xóm rộng thêm 0,75 đơn vị. Trong mỗi lần tính vận tốc, hệ thống đọc lại vị trí collider và kiểm tra hàng xóm còn hoạt động, còn sống và đang bật separation.
- Mỗi hàng xóm trong vùng an toàn tạo một hướng đẩy ra xa với trọng số `1 - khoảng cách / khoảng cách an toàn`. Hai enemy trùng tâm chọn hai hướng ngang đối nhau theo ID. Khi lực tách triệt tiêu trong lúc collider chồng lấn, dùng hướng tách khỏi enemy chồng sâu nhất.
- Tổng lực tách được giới hạn trước khi cộng vào vận tốc mong muốn. Vận tốc đích được giới hạn theo tốc độ gốc, với mức tối thiểu 1 đơn vị/giây để enemy đứng yên có thể tách ra. Shooter và Deployer áp dụng phần chỉnh hướng trước nội suy vận tốc.

Thuật toán dùng vị trí hiện tại. Pha đuổi, lao, bay vòng và thả minion vẫn do từng class điều khiển. Dự đoán đường bay, phối hợp đội hình và né chướng ngại vật nằm ngoài phạm vi lần này.

## Kiểm tra

Đã biên dịch Assembly-CSharp bằng trình biên dịch đi kèm Unity 6000.3.9f1 với tham số dự án. Cần kiểm tra Play Mode và Android để chốt độ mạnh và chi phí thực tế.

1. Cho nhiều Chaser đuổi cùng lúc và xác nhận chúng tách ngang khi tụ gần nhau, vẫn có thể chạm người chơi.
2. Cho hai Shooter bay ngược chiều và trộn thêm Deployer. Kiểm tra quỹ đạo, khả năng bắn và nhịp thả minion.
3. Tắt checkbox trên một instance. Xác nhận nó dùng vận tốc gốc và các enemy khác bỏ qua nó khi tách. Thử chết và kích hoạt lại enemy từ pool.
4. Trên Android, so sánh CPU frame time và GC Alloc của cùng một đợt đông khi tắt và khi bật separation.
