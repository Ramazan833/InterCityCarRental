document.getElementById("sendBtn").addEventListener("click", sendMessage);

const chatBox = document.getElementById("chatBox");
const input = document.getElementById("userInput");

let conversationStage = "greeting"; // для отслеживания контекста
let selectedPurpose = "";
let userBudget = 0;

function sendMessage() {
    const message = input.value.trim();
    if (message === "") return;

    addMessage(message, "user");
    input.value = "";

    setTimeout(() => handleAIResponse(message), 600);
}

function addMessage(text, sender) {
    const msg = document.createElement("div");
    msg.className = sender === "user" ? "user-message" : "bot-message";
    msg.innerHTML = text;
    chatBox.appendChild(msg);
    chatBox.scrollTop = chatBox.scrollHeight;
}

function handleAIResponse(message) {
    message = message.toLowerCase();

    // 🎯 Этап 1: приветствие
    if (conversationStage === "greeting") {
        addMessage("👋 Привет! Куда вы планируете поездку — в горы, по межгороду или с семьёй?", "bot");
        conversationStage = "purpose";
        return;
    }

    // 🚗 Этап 2: выбор направления
    if (conversationStage === "purpose") {
        if (message.includes("горы")) {
            selectedPurpose = "mountain";
            showCarOptions("mountain");
            conversationStage = "budget";
            return;
        } else if (message.includes("межгород")) {
            selectedPurpose = "city";
            showCarOptions("city");
            conversationStage = "budget";
            return;
        } else if (message.includes("семь")) {
            selectedPurpose = "family";
            showCarOptions("family");
            conversationStage = "budget";
            return;
        } else {
            addMessage("😅 Уточните, пожалуйста — в горы, по межгороду или с семьёй?", "bot");
            return;
        }
    }

    // 💰 Этап 3: обработка бюджета
    if (conversationStage === "budget") {
        const number = parseInt(message.replace(/\D/g, ""));
        if (isNaN(number)) {
            addMessage("💵 Укажите, пожалуйста, ваш бюджет в тенге (например: 20000).", "bot");
            return;
        }
        userBudget = number;
        recommendCarBasedOnBudget(selectedPurpose, userBudget);
        conversationStage = "done";
        return;
    }

    // 🔁 Этап 4: после финального ответа
    if (conversationStage === "done") {
        addMessage("🚗 Хотите рассмотреть другие варианты? Напишите, например: 'Для поездки с семьёй'", "bot");
        conversationStage = "purpose";
    }
}

// 🚘 Вывод предложений по направлению
function showCarOptions(purpose) {
    if (purpose === "mountain") {
        addMessage(`
            🏔 <b>Для поездки в горы</b> подойдут внедорожники:
            <ul>
                <li><b>Toyota Land Cruiser</b> — от 45 000 ₸/день</li>
                <li><b>Nissan Patrol</b> — от 42 000 ₸/день</li>
            </ul>
            📊 <b>Статистика:</b><br>
            - Надёжность: 97%<br>
            - Комфорт: 90%<br>
            - Средний расход: 12–14 л/100 км
            <br><br>💬 Укажите ваш бюджет, чтобы подобрать лучший вариант.
        `, "bot");
    } else if (purpose === "city") {
        addMessage(`
            🚗 <b>Для межгорода</b> подойдут экономичные седаны:
            <ul>
                <li><b>Kia Optima</b> — от 22 000 ₸/день</li>
                <li><b>Hyundai Sonata</b> — от 20 000 ₸/день</li>
            </ul>
            📊 <b>Статистика:</b><br>
            - Экономичность: 87%<br>
            - Комфорт: 92%<br>
            - Средний расход: 7–8 л/100 км
            <br><br>💬 Укажите ваш бюджет.
        `, "bot");
    } else if (purpose === "family") {
        addMessage(`
            👨‍👩‍👧 <b>Для поездки с семьёй</b> подойдут минивэны:
            <ul>
                <li><b>Toyota Alphard</b> — от 38 000 ₸/день</li>
                <li><b>Kia Carnival</b> — от 35 000 ₸/день</li>
            </ul>
            📊 <b>Статистика:</b><br>
            - Вместительность: 95%<br>
            - Безопасность: 93%<br>
            - Комфорт: 94%
            <br><br>💬 Укажите ваш бюджет.
        `, "bot");
    }
}

// 💡 Финальная рекомендация по бюджету
function recommendCarBasedOnBudget(purpose, budget) {
    if (purpose === "mountain") {
        if (budget >= 45000) addMessage("✅ Рекомендуем <b>Toyota Land Cruiser</b> — надёжный внедорожник, идеально подходит для гор!", "bot");
        else if (budget >= 42000) addMessage("✅ Рекомендуем <b>Nissan Patrol</b> — отличное соотношение цены и мощности!", "bot");
        else addMessage("😕 К сожалению, в вашем бюджете нет внедорожников, попробуйте увеличить сумму.", "bot");
    } else if (purpose === "city") {
        if (budget >= 22000) addMessage("✅ Рекомендуем <b>Kia Optima</b> — комфорт и экономия топлива.", "bot");
        else if (budget >= 20000) addMessage("✅ Рекомендуем <b>Hyundai Sonata</b> — экономичный вариант для межгорода.", "bot");
        else addMessage("😕 Пока нет предложений в этом бюджете.", "bot");
    } else if (purpose === "family") {
        if (budget >= 38000) addMessage("✅ Рекомендуем <b>Toyota Alphard</b> — максимум комфорта и безопасности для семьи.", "bot");
        else if (budget >= 35000) addMessage("✅ Рекомендуем <b>Kia Carnival</b> — отличное семейное авто.", "bot");
        else addMessage("😕 Для поездки с семьёй лучше рассмотреть бюджет от 35 000 ₸.", "bot");
    }
}
