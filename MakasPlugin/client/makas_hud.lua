-- makas_hud.lua (redesigned UI)
-- Client-side CSP Lua script to show Makas HUD with improved visuals and animation

-- Config defaults (can be overridden by creating extension/lua/makas_hud_config.json)
local defaultConfig = {
    logoPath = "ui/makas_logo.png",
    logoSize = 64,
    cornerX = 20,
    cornerY = 20,
    scale = 1.0,
    showTop = true,
    popupDuration = 3.0,
    popupWidth = 420,
    popupHeight = 72,
    fontSize = 20,
}

local cfg = defaultConfig
local playerTotal = 0
local popupTimer = 0
local popupText = ""
local popupAlpha = 0
local popupFadeSpeed = 4.0
local borderAnim = 0

local function tryLoadConfig()
    local ok, content = pcall(ac.readFile, "extension/lua/makas_hud_config.json")
    if not ok or not content then return end
    local ok2, decoded = pcall(ac.decodeJson, content)
    if ok2 and type(decoded) == "table" then
        for k,v in pairs(decoded) do cfg[k] = v end
    end
end

function script.init()
    tryLoadConfig()

    ac.onLuaMessage("makas_update", function(sender, payload)
        local ok, data = pcall(ac.decodeJson, payload)
        if not ok or type(data) ~= "table" then
            ac.setSystemMessage("Makas", "Malformed data from server")
            return
        end
        local points = data.points or 0
        local total = data.total or 0
        popupText = string.format("+%d Makas! (Toplam %d)", points, total)
        popupTimer = cfg.popupDuration
        playerTotal = total
    end)

    ac.onLuaMessage("makas_reset", function(sender, payload)
        playerTotal = 0
        popupText = "Kaza: puanınız sıfırlandı"
        popupTimer = cfg.popupDuration
    end)

    popupTimer = 0
end

local function drawRoundedRect(x,y,w,h, r, cr, cg, cb, ca)
    -- fallback: draw rectangle (CSP may not have rounded rect)
    ac.drawRect(x,y,w,h, cr, cg, cb, ca)
end

local function drawLogo(x,y,size)
    pcall(function() ac.drawImage(cfg.logoPath, x, y, size, size) end)
end

function script.update(dt)
    if popupTimer > 0 then
        popupTimer = popupTimer - dt
        popupAlpha = math.min(1, popupAlpha + dt * popupFadeSpeed)
    else
        popupAlpha = math.max(0, popupAlpha - dt * popupFadeSpeed)
    end

    borderAnim = (borderAnim + dt * 2) % (math.pi * 2)
end

function script.draw()
    local sw = ac.getScreenWidth()
    local sh = ac.getScreenHeight()

    local scale = cfg.scale or 1.0
    local logoSize = (cfg.logoSize or 64) * scale
    local lx = cfg.cornerX or 20
    local ly = cfg.cornerY or 20

    -- draw logo
    drawLogo(lx, ly, logoSize)

    -- draw corner total
    if cfg.showTop then
        local text = string.format("Makas: %d", playerTotal)
        local tx = lx
        local ty = ly + logoSize + 10
        ac.drawText(text, tx, ty, cfg.fontSize * scale, 255, 255, 255)
    end

    -- draw popup center top
    if popupAlpha > 0 then
        local w = (cfg.popupWidth or 420) * scale
        local h = (cfg.popupHeight or 72) * scale
        local sx = (sw - w) / 2
        local sy = 100
        -- background
        ac.drawRect(sx, sy, w, h, 0, 0, 0, math.floor(200 * popupAlpha))
        -- animated border
        local borderAlpha = math.floor(150 + 100 * math.sin(borderAnim) * popupAlpha)
        ac.drawRect(sx-2, sy-2, w+4, h+4, 50, 150, 255, borderAlpha)
        -- text
        ac.drawText(popupText, sx + 20, sy + h/2 - (cfg.fontSize*scale)/2, cfg.fontSize * 1.2 * scale, 255, 255, 255)
    end
end

-- Prevent clickable links: script does not create any clickable UI elements
-- Users can change config in extension/lua/makas_hud_config.json (text file)
