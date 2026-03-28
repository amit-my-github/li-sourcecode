resource "aws_ebs_volume" "logs" {
  count             = var.instance.count
  availability_zone = var.instance.env.availability_zones[count.index]
  size              = 2
  type              = "gp3"
  encrypted         = true

  tags = {
    Name         = upper("${var.instance.hostname}${count.index + 1}-log")
    map-migrated = var.instance.be_zk.map_migrated[count.index]
  }

}

resource "aws_volume_attachment" "logs" {
  count = var.instance.count

  device_name  = "/dev/sdf"
  volume_id    = aws_ebs_volume.logs[count.index].id
  instance_id  = aws_instance.be_zk[count.index].id
  force_detach = true

  depends_on = [
    aws_ebs_volume.logs
  ]

}

resource "aws_ebs_volume" "data" {
  count = var.instance.count

  availability_zone = var.instance.env.availability_zones[count.index]
  size              = var.instance.be_zk.data_volume_size
  type              = "gp3"
  encrypted         = true

  tags = {
    Name         = upper("${var.instance.hostname}${count.index + 1}-data")
    map-migrated = var.instance.be_zk.map_migrated[count.index]
  }

  lifecycle {
    prevent_destroy = true
  }

}

resource "aws_volume_attachment" "data" {
  count = var.instance.count

  device_name  = "/dev/sdg"
  volume_id    = aws_ebs_volume.data[count.index].id
  instance_id  = aws_instance.be_zk[count.index].id
  force_detach = true

  depends_on = [
    aws_ebs_volume.data
  ]

}

