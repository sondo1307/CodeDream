# Image chấm bài: đủ 7 ngôn ngữ của web học code. Code học sinh biên dịch và chạy trong container tạo từ image này
# (không mạng, ổ đĩa chỉ đọc, giới hạn RAM / số tiến trình — xem ChayCode/HopDocker.cs).
# Build: docker build -t codedream-cham:1 trien-khai/docker
FROM ubuntu:24.04

ENV DEBIAN_FRONTEND=noninteractive \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1 LANG=C.UTF-8

RUN apt-get update \
 && apt-get install -y --no-install-recommends \
      build-essential python3 python3-numpy openjdk-17-jdk-headless nodejs golang-go ca-certificates curl coreutils \
 && rm -rf /var/lib/apt/lists/*

# .NET 10 SDK (C#), cài vào /usr/share/dotnet.
RUN curl -fsSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh \
 && bash /tmp/dotnet-install.sh --channel 10.0 --install-dir /usr/share/dotnet \
 && ln -s /usr/share/dotnet/dotnet /usr/bin/dotnet \
 && rm /tmp/dotnet-install.sh \
 && dotnet --version

# /cache: cache dùng chung cho bước biên dịch (Go build cache, NuGet) — gắn bằng volume, ai cũng ghi được.
# /bai: nơi gắn thư mục bài làm.
RUN mkdir -p /cache /bai && chmod 1777 /cache

WORKDIR /bai
