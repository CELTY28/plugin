-- makas_hud.lua
-- Client-side CSP Lua script to show Makas HUD when server sends 'makas_update' messages

function script.init()
    -- register handler once
    ac.onLuaMessage("makas_update", function(sender, payload)
        -- payload expected as JSON: { points = 10, total = 42 }
        local ok, data = pcall(ac.decodeJson, payload)
        if not ok then
            ac.setSystemMessage("Makas", "Malformed data from server")
            return
        end

        local points = data.points or 0
        local total = data.total or 0

        -- temporary popup
        showPopup(points, total)

        -- update persistent total (for HUD corner)
        playerTotal = total
    end)

    playerTotal = 0
    popupTimer = 0
    popupText = ""
end

function showPopup(points, total)
    popupText = string.format("+%d Makas! (Toplam %d)", points, total)
    popupTimer = 3.0 -- gösterim süresi saniye
end

function script.update(dt)
    if popupTimer > 0 then
        popupTimer = popupTimer - dt
    end
end

function script.draw()
    -- draw logo top-left
    local x, y = 20, 20
    ac.drawImage("ui/makas_logo.png", x, y, 64, 64)

    -- draw persistent total bottom-left
    local tw, th = ac.getTextSize(tostring(playerTotal), 20)
    ac.drawText(string.format("Makas: %d", playerTotal), x, 100, 20, 255,255,255)

    -- draw popup centered top
    if popupTimer > 0 then
        local w = 400
        local h = 60
        local sx = (ac.getScreenWidth() - w) / 2
        local sy = 100
        ac.drawRect(sx, sy, w, h, 0,0,0,200)
        ac.drawText(popupText, sx + 20, sy + 18, 22, 255, 255, 255)
    end
end
