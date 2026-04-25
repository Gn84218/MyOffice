POST 新增資料:
{
  "acpdCname": "王小明",
  "acpdEname": "Ming Wang",
  "acpdSname": "小明",
  "acpdEmail": "ming@example.com",
  "acpdStatus": 0,
  "acpdStop": false,
  "acpdStopMemo": "",
  "acpdLoginID": "ming001",
  "acpdLoginPWD": "123456",
  "acpdMemo": "Swagger 新增測試資料",
  "acpdNowID": "admin"
}

PUT 更新資料用:
{
  "acpdCname": "王小明更新",
  "acpdEname": "Ming Wang Update",
  "acpdSname": "小明",
  "acpdEmail": "ming.update@example.com",
  "acpdStatus": 1,
  "acpdStop": false,
  "acpdStopMemo": "",
  "acpdLoginID": "ming001",
  "acpdLoginPWD": "654321",
  "acpdMemo": "Swagger 更新測試資料",
  "acpdUPDID": "admin"
}

測 400用:
{
  "acpdCname": "",
  "acpdEname": "Test",
  "acpdSname": "T",
  "acpdEmail": "test@example.com",
  "acpdStatus": 0,
  "acpdStop": false,
  "acpdStopMemo": "",
  "acpdLoginID": "test001",
  "acpdLoginPWD": "123456",
  "acpdMemo": "測試 400",
  "acpdNowID": "admin"
}

