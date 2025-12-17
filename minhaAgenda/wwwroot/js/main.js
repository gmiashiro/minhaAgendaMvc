document.addEventListener('DOMContentLoaded', () => {
    const isCalendarPage = document.getElementById('calendarDays');
    if (isCalendarPage) {
        initCalendar();
    }
});

/**
 * LÓGICA DO CALENDÁRIO
 */
let currentDate = new Date();

function initCalendar() {
    const prevBtn = document.getElementById('prevMonth');
    const nextBtn = document.getElementById('nextMonth');

    renderCalendar(currentDate);

    prevBtn.addEventListener('click', () => {
        currentDate.setMonth(currentDate.getMonth() - 1);
        renderCalendar(currentDate);
    });

    nextBtn.addEventListener('click', () => {
        currentDate.setMonth(currentDate.getMonth() + 1);
        renderCalendar(currentDate);
    });
}

function renderCalendar(date) {
    const calendarDays = document.getElementById('calendarDays');
    const monthYearText = document.getElementById('monthYear');

    calendarDays.innerHTML = '';

    const year = date.getFullYear();
    const month = date.getMonth();

    const monthNames = ["Janeiro", "Fevereiro", "Março", "Abril", "Maio", "Junho", "Julho", "Agosto", "Setembro", "Outubro", "Novembro", "Dezembro"];
    monthYearText.innerText = `${monthNames[month]} ${year}`;

    const firstDayIndex = new Date(year, month, 1).getDay();
    const lastDay = new Date(year, month + 1, 0).getDate();

    for (let i = 0; i < firstDayIndex; i++) {
        const emptyDiv = document.createElement('div');
        emptyDiv.classList.add('day-cell', 'empty');
        calendarDays.appendChild(emptyDiv);
    }

    const today = new Date();

    // Dias preenchidos
    for (let i = 1; i <= lastDay; i++) {
        const dayDiv = document.createElement('div');
        dayDiv.innerText = i;
        dayDiv.classList.add('day-cell');

        // Formata data para dd-mm-aaaa
        const dateKey = `${String(i).padStart(2, '0')}-${String(month + 1).padStart(2, '0')}-${year}`;

        if (i === today.getDate() && month === today.getMonth() && year === today.getFullYear()) {
            dayDiv.classList.add('today');
        }

        dayDiv.addEventListener('click', () => {
            window.location.href = `/Home/EditarNota?data=${dateKey}`;
        });

        calendarDays.appendChild(dayDiv);
    }
}