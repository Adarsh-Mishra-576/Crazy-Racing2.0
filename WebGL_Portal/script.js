document.addEventListener("DOMContentLoaded", () => {
  const fullscreenBtn = document.getElementById("fullscreenBtn");
  const demoHudBtn = document.getElementById("demoHudBtn");
  const gameContainer = document.getElementById("gameContainer");
  const demoHud = document.getElementById("demoHud");
  const hudSpeed = document.getElementById("hudSpeed");
  const hudNitro = document.getElementById("hudNitro");
  const progressBar = document.getElementById("progressBar");
  const statusText = document.getElementById("statusText");

  let demoInterval = null;

  fullscreenBtn.addEventListener("click", () => {
    if (!document.fullscreenElement) {
      gameContainer.requestFullscreen?.();
    } else {
      document.exitFullscreen?.();
    }
  });

  demoHudBtn.addEventListener("click", () => {
    const isHidden = demoHud.classList.contains("hidden");
    demoHud.classList.toggle("hidden", !isHidden);
    if (isHidden) {
      let speed = 0;
      let nitro = 100;
      progressBar.style.width = "100%";
      statusText.textContent = "Demo HUD Active (Press W/F in Unity build)";
      demoInterval = setInterval(() => {
        speed = (speed + Math.floor(Math.random() * 14)) % 280;
        nitro = nitro > 15 ? nitro - 2 : 100;
        hudSpeed.textContent = speed;
        hudNitro.textContent = `${nitro}%`;
      }, 150);
    } else {
      clearInterval(demoInterval);
      statusText.textContent = "Waiting for Unity Build...";
    }
  });
});
