/** @type {import('tailwindcss').Config} */
export default {
    content: ["./index.html", "./src/**/*.{js,ts,jsx,tsx}"],
    theme: {
        extend: {
            colors: {
                night: '#1a1433',     // page
                room: '#231b45',      // map floor, panel
                desk: '#32285c',      // controls, unlit screens
                line: '#453a75',      // borders
                haze: '#b3a8d9',      // secondary text
                star: '#f3efff',      // text
                lamp: '#ffd166',      // free desk, primary action
                flare: '#ff8fa3',     // reserved, errors
            },
            fontFamily: {
                display: ['"Unbounded Variable"', 'sans-serif'],
                sans: ['"Figtree Variable"', 'system-ui', 'sans-serif'],
            },
        },
    },
    plugins: [],
}
