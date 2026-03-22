<template>
  <form @submit.prevent="register">
    <div>
      <input v-model="name" type="text" placeholder="Your Name" required />
    </div>
    <div>
      <input v-model="email" type="email" placeholder="Your Email" required />
    </div>
    <button type="submit" :disabled="loading">Register</button>
    <div v-if="message" :class="{'success': success, 'error': !success}">{{ message }}</div>
  </form>
</template>

<script>
import axios from 'axios';

export default {
  name: 'RegistrationForm',
  props: ['eventId'],
  data() {
    return {
      name: '',
      email: '',
      message: '',
      success: false,
      loading: false
    };
  },
  methods: {
    async register() {
      this.loading = true;
      this.message = '';
      try {
        const res = await axios.post('http://localhost:5000/api/registrations', {
          eventId: this.eventId,
          name: this.name,
          email: this.email
        });
        this.success = true;
        this.message = res.data.message || 'Registration successful!';
        this.name = '';
        this.email = '';
        this.$emit('registered');
      } catch (e) {
        this.success = false;
        this.message = e.response?.data?.message || 'Registration failed.';
      }
      this.loading = false;
    }
  }
};
</script>

<style scoped>
form {
  margin-top: 12px;
}
input {
  margin-bottom: 8px;
  padding: 6px;
  width: 180px;
}
button {
  padding: 6px 16px;
  background: #1976d2;
  color: #fff;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}
button:disabled {
  background: #aaa;
  cursor: not-allowed;
}
.success {
  color: #1976d2;
  margin-top: 8px;
}
.error {
  color: #c00;
  margin-top: 8px;
}
</style>
