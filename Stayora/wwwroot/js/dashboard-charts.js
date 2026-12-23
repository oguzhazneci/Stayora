(() => {
    if (typeof Chart === 'undefined') return;

    const root = document.documentElement;
    const lang = root.lang || 'tr';
    const css = name => getComputedStyle(root).getPropertyValue(name).trim();
    const reducedMotion = matchMedia('(prefers-reduced-motion: reduce)').matches;
    const formats = {
        currency: new Intl.NumberFormat(lang, { style: 'currency', currency: 'EUR', maximumFractionDigits: 0 }),
        percent: new Intl.NumberFormat(lang, { style: 'percent', maximumFractionDigits: 1 })
    };

    Chart.defaults.font.family = getComputedStyle(document.body).fontFamily;
    Chart.defaults.color = css('--st-muted');

    const barDataset = (data, series, index, surface) => ({
        backgroundColor: css(series.colorVar),
        borderColor: surface,
        borderWidth: index > 0 ? { bottom: 2 } : 0,
        borderSkipped: false,
        // Round the top of a stack only: a segment with another non-zero segment above it stays square.
        borderRadius: context => data.series.slice(index + 1).some(s => s.values[context.dataIndex] > 0) ? 0 : { topLeft: 4, topRight: 4 },
        maxBarThickness: 24
    });

    const lineDataset = (data, series, surface) => {
        const color = css(series.colorVar);
        return {
            borderColor: color,
            backgroundColor: color,
            borderWidth: 2,
            tension: 0,
            pointRadius: 4,
            pointHoverRadius: 6,
            pointBorderColor: surface,
            pointBorderWidth: 2,
            segment: { borderDash: context => data.forecastFrom !== null && context.p1DataIndex > data.forecastFrom ? [6, 4] : undefined }
        };
    };

    document.querySelectorAll('[data-chart]').forEach(canvas => {
        const data = JSON.parse(document.getElementById(canvas.dataset.chart).textContent);
        const format = formats[data.format];
        const isBar = data.type === 'bar';
        const multiple = data.series.length > 1;
        const stacked = isBar && multiple;
        const surface = css('--st-surface');

        new Chart(canvas, {
            type: data.type,
            data: {
                labels: data.labels,
                datasets: data.series.map((series, index) => ({ label: series.name, data: series.values, ...(isBar ? barDataset(data, series, index, surface) : lineDataset(data, series, surface)) }))
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                animation: reducedMotion ? false : { duration: 400 },
                interaction: { mode: 'index', intersect: false },
                scales: {
                    x: { stacked, grid: { display: false }, border: { color: css('--st-border') } },
                    y: { stacked, beginAtZero: true, border: { display: false }, grid: { color: css('--st-border') }, ticks: { maxTicksLimit: 5, callback: value => format.format(value) } }
                },
                plugins: {
                    legend: { display: multiple, position: 'top', align: 'end', labels: { usePointStyle: true, pointStyle: 'rectRounded', boxWidth: 10, boxHeight: 10, color: css('--st-text') } },
                    tooltip: {
                        filter: item => !stacked || item.parsed.y > 0,
                        callbacks: {
                            title: items => data.tooltipTitles[items[0].dataIndex],
                            label: item => `${item.dataset.label}: ${format.format(item.parsed.y)}`,
                            footer: items => stacked && items.length > 1 ? `${data.totalLabel}: ${format.format(items.reduce((sum, item) => sum + item.parsed.y, 0))}` : ''
                        }
                    }
                }
            }
        });
    });
})();