resource "aws_ebs_volume" "linux_logs" {
  count             = var.instance.count
  availability_zone = var.instance.env.availability_zones[count.index]
  size              = 5
  encrypted         = true

  tags = {
    Name = upper("${var.instance.ping_federate.hostname}${count.index + 1}-log")
  }

}

resource "aws_volume_attachment" "linux_logs" {
  count = var.instance.count

  device_name  = "/dev/sdf"
  volume_id    = aws_ebs_volume.linux_logs[count.index].id
  instance_id  = aws_instance.ping_federate[count.index].id
  force_detach = true

}

resource "aws_ebs_volume" "data" {
  count = var.instance.count

  availability_zone = var.instance.env.availability_zones[count.index]
  size              = var.instance.ping_federate.data_volume_size
  encrypted         = true

  tags = {
    Name = upper("${var.instance.ping_federate.hostname}${count.index + 1}-data")
  }

  lifecycle {
    prevent_destroy = false
  }

}

resource "aws_volume_attachment" "data" {
  count = var.instance.count

  device_name  = "/dev/sdg"
  volume_id    = aws_ebs_volume.data[count.index].id
  instance_id  = aws_instance.ping_federate[count.index].id
  force_detach = true

}
