import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
    vus: 50,
    duration: '30s',

    thresholds: {
        http_req_duration: ['p(95)<1000'],
        http_req_failed: ['rate<0.01']
    }
};

export default function () {

    // Login API
    const loginPayload = JSON.stringify({
        username: 'admin',
        password: 'password'
    });

    const loginHeaders = {
        headers: {
            'Content-Type': 'application/json'
        }
    };

    const loginResponse = http.post(
        'http://localhost:5158/api/v1/auth/login',
        loginPayload,
        loginHeaders
    );

    check(loginResponse, {
        'login successful': (r) => r.status === 200
    });

    const token =
        loginResponse.json('token');

    // Statement API
    const statementResponse = http.get(
        'http://localhost:5158/api/v1/statements/11111111-1111-1111-1111-111111111111?from=2026-05-01&to=2026-05-31&page=1&pageSize=10',
        {
            headers: {
                Authorization: `Bearer ${token}`
            }
        });

    check(statementResponse, {
        'statement api success':
            (r) => r.status === 200
    });

    sleep(1);
}