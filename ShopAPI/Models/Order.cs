using System;
using System.Collections.Generic;

namespace ShopAPI.Models
{
    // Статусы заказа
    public enum OrderStatus
    {
        Pending,      // В обработке
        Processing,   // Готовится
        Shipped,      // Отправлен
        Delivered,    // Доставлен
        Cancelled     // Отменен
    }

    public class Order
    {
        public int Id { get; set; }                      // Номер заказа
        public string CustomerName { get; set; } = string.Empty;  // Имя покупателя
        public DateTime CreatedAt { get; set; }          // Дата создания
        public OrderStatus Status { get; set; }          // Статус заказа

        // НАВИГАЦИОННОЕ СВОЙСТВО - связь с позициями заказа
        // Один заказ может содержать много позиций
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}