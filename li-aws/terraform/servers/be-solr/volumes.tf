resource "aws_ebs_volume" "logs" {
  count             = var.instance.count
  availability_zone = var.instance.env.availability_zones[count.index]
  size              = 5
  type              = "gp3"
  encrypted         = true

  tags = {
    Name         = upper("${var.instance.hostname}${count.index + 1}-log")
    map-migrated = var.instance.be_solr.map_migrated[count.index]
  }

}

resource "aws_volume_attachment" "logs" {
  count = var.instance.count

  device_name  = "/dev/sdf"
  volume_id    = aws_ebs_volume.logs[count.index].id
  instance_id  = aws_instance.be_solr[count.index].id
  force_detach = true

  depends_on = [
    aws_ebs_volume.logs
  ]

}

resource "aws_ebs_volume" "data" {
  count = var.instance.count

  availability_zone = var.instance.env.availability_zones[count.index]
  size              = var.instance.be_solr.data_volume_size
  type              = "gp3"
  encrypted         = true

  tags = {
    Name         = upper("${var.instance.hostname}${count.index + 1}-data")
    map-migrated = var.instance.be_solr.map_migrated[count.index]
  }

  lifecycle {
    prevent_destroy = true
  }

}

resource "aws_volume_attachment" "data" {
  count = var.instance.count

  device_name  = "/dev/sdg"
  volume_id    = aws_ebs_volume.data[count.index].id
  instance_id  = aws_instance.be_solr[count.index].id
  force_detach = true

  depends_on = [
    aws_ebs_volume.data
  ]

}

