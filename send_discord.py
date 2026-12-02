import sys
import requests

# 복사한 디스코드 웹훅 URL을 여기에 넣으세요
DISCORD_WEBHOOK_URL = "https://discordapp.com/api/webhooks/1504758589099610123/MkAmJNVlYMb5DydfRJAzCrzaCJFTei4adjGk0jlOQGcOMvPwtNhpWuI3AWbhiKT-3bl8"

def send_notification(message):
    payload = {"content": message}
    try:
        requests.post(DISCORD_WEBHOOK_URL, json=payload)
        print("디스코드 알림 전송 성공!")
    except Exception as e:
        print(f"알림 전송 실패: {e}")

if __name__ == "__main__":
    # 터미널에서 넘겨준 인자값(메시지)을 디코로 쏩니다.
    msg = sys.argv[1] if len(sys.argv) > 1 else "Cursor 작업이 완료되었습니다!"
    send_notification(msg)