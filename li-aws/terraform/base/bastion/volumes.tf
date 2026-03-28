resource "aws_ebs_volume" "linux_logs" {

  availability_zone = var.instance.env.availability_zones.0
  size              = 5
  encrypted         = true

  tags = {
    Name         = upper("${var.instance.hostname}-log")
    map-migrated = var.instance.env.map_migrated
  }

}

resource "aws_volume_attachment" "linux_logs" {

  device_name  = "/dev/sdd"
  volume_id    = aws_ebs_volume.linux_logs.id
  instance_id  = aws_instance.bastion.id
  force_detach = true

}

resource "aws_ebs_volume" "data" {

  availability_zone = var.instance.env.availability_zones.0
  size              = 10
  encrypted         = true

  tags = {
    Name         = upper("${var.instance.hostname}-data")
    map-migrated = var.instance.env.map_migrated
  }

}

resource "aws_volume_attachment" "data" {

  device_name  = "/dev/sde"
  volume_id    = aws_ebs_volume.data.id
  instance_id  = aws_instance.bastion.id
  force_detach = true

}
