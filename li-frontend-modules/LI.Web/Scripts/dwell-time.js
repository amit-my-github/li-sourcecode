function DwellTime() {
  this.startTime = null;
  this.stopTime = null;
  this.elapsedSeconds = 0;
  this.start = function () {
    this.reset();
    this.startTime = new Date();
  };
  this.stop = function () {
    this.stopTime = new Date();
    var seconds = 0;
    if (this.startTime !== null) {
      seconds = Math.round((this.stopTime.getTime() - this.startTime.getTime()) / 1000);
      if (seconds === 0) {
        seconds = 1;
      }
    }
    this.elapsedSeconds = seconds;
  };
  this.reset = function () {
    this.startTime = null;
    this.stopTime = null;
    this.elapsedSeconds = 0;
  };
}
