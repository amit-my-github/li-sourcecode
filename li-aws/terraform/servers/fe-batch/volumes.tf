resource "aws_ebs_volume" "windows_data" {
  count = var.instance.count

  availability_zone = var.instance.env.availability_zones[count.index]
  size              = var.instance.fe_batch.data_volume_size
  encrypted         = true
  type              = "gp3"

  tags = {
    Name         = upper("${var.instance.fe_batch.hostname}${count.index + 1}-data")
    map-migrated = var.instance.fe_batch.map_migrated[count.index]
  }

  lifecycle {
    prevent_destroy = false
  }

}

resource "aws_volume_attachment" "windows_data" {
  count = var.instance.count

  device_name  = "xvde"
  volume_id    = aws_ebs_volume.windows_data[count.index].id
  instance_id  = aws_instance.fe_batch[count.index].id
  force_detach = true

}
