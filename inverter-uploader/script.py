import asyncio
import goodwe
import time
import json
from azure.storage.blob import BlobServiceClient

async def get_runtime_data():
    ip_address = '192.168.100.32'

    inverter = await goodwe.connect(ip_address)
    runtime_data = await inverter.read_runtime_data()

    data = {}

    for sensor in inverter.sensors():
        if sensor.id_ in runtime_data:
            data[sensor.name] = f"{runtime_data[sensor.id_]} {sensor.unit}"

    timestamp = int(time.time())
    text = json.dumps(data)

    connection_string = ""
    service_client = BlobServiceClient.from_connection_string(connection_string)
    container_name = "inverter-uploads"
    container_client = service_client.get_container_client(container_name)
    container_client.upload_blob(name=f"{timestamp}.json", data=text, overwrite=True)

while True:
    start = time.perf_counter()
    try:
        print(f"Fetching & uploading ...", flush = True)
        asyncio.run(get_runtime_data())
        duration_ms = int((time.perf_counter() - start) * 1000)
        print(f"Done in {duration_ms} ms. Sleeping ...", flush = True)
        time.sleep(30)

    except Exception as ex:
        duration_ms = int((time.perf_counter() - start) * 1000)
        print(f"Ein Unglück ist widerfahren nach {duration_ms} ms: {ex}", flush = True)
        time.sleep(60)
