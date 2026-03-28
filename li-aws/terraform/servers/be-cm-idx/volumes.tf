resource "aws_ebs_volume" "linux_logs" {
  count = var.instance.count

  availability_zone = var.instance.env.availability_zones[count.index]
  size              = 10
  encrypted         = true

  tags = {
    Name         = upper("${var.instance.hostname}${count.index + 1}-log")
    map-migrated = var.instance.be_cm_idx.map_migrated[count.index]
  }

}

resource "aws_volume_attachment" "linux_logs" {
  count = var.instance.count

  device_name  = "/dev/sdf"
  volume_id    = aws_ebs_volume.linux_logs[count.index].id
  instance_id  = aws_instance.be_cm_idx[count.index].id
  force_detach = true

}

resource "aws_ebs_volume" "data" {
  count             = var.instance.count
  availability_zone = var.instance.env.availability_zones[count.index]
  size              = var.instance.be_cm_idx.data_volume_size
  encrypted         = true

  tags = {
    Name         = upper("${var.instance.hostname}${count.index + 1}-data")
    map-migrated = var.instance.be_cm_idx.map_migrated[count.index]
  }

  lifecycle {
    prevent_destroy = true
  }

}

resource "aws_volume_attachment" "data" {
  count        = var.instance.count
  device_name  = "/dev/sdg"
  volume_id    = aws_ebs_volume.data[count.index].id
  instance_id  = aws_instance.be_cm_idx[count.index].id
  force_detach = true

}
