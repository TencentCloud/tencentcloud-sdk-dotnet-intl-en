/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Intlpartnersmgt.V20220928.Models
{
    using System.Collections.Generic;

    public class CustomerOrderData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Large order number.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BigDealId")]
        public string BigDealId{ get; set; }

        /// <summary>
        /// <p>Sub-order number.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderId")]
        public string OrderId{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Payment time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayTime")]
        public string PayTime{ get; set; }

        /// <summary>
        /// <p>Order status.</p><p>Valid values:</p><ul><li>1: Unpaid</li><li>2: Processing</li><li>5: Completed</li><li>7: Canceled</li><li>8: Expired</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>Transaction type.</p><p>Valid values:</p><ul><li>prePurchase: Prepaid new purchase</li><li>preUpgrade: Prepaid upgrade</li><li>preDowngrade: Prepaid downgrade</li><li>preRenew: Prepaid renewal</li><li>preRefund: Prepaid refund</li><li>preModifyBand: Prepaid bandwidth adjustment</li><li>postPurchase: Postpaid new purchase</li><li>postModify: Postpaid configuration change</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// <p>Billing mode.</p><p>Valid values:</p><ul><li>0: Postpaid</li><li>1: Prepaid</li><li>2: Reserved instance</li><li>5: Spot instance</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public long? PayMode{ get; set; }

        /// <summary>
        /// <p>Payer uin.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayerUin")]
        public ulong? PayerUin{ get; set; }

        /// <summary>
        /// <p>Order owner uin.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public ulong? OwnerUin{ get; set; }

        /// <summary>
        /// <p>Group management uin.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminUin")]
        public ulong? AdminUin{ get; set; }

        /// <summary>
        /// <p>Operator.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperatorUin")]
        public ulong? OperatorUin{ get; set; }

        /// <summary>
        /// <p>Product code.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductCode")]
        public string ProductCode{ get; set; }

        /// <summary>
        /// <p>Product code name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// <p>Subproduct code.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubProductCode")]
        public string SubProductCode{ get; set; }

        /// <summary>
        /// <p>Subproduct code name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubProductName")]
        public string SubProductName{ get; set; }

        /// <summary>
        /// <p>Resource id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>Product details.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductInfo")]
        public ProductInfo[] ProductInfo{ get; set; }

        /// <summary>
        /// <p>Duration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeSpan")]
        public string TimeSpan{ get; set; }

        /// <summary>
        /// <p>Time unit.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeUnit")]
        public string TimeUnit{ get; set; }

        /// <summary>
        /// <p>Currency.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Currency")]
        public string Currency{ get; set; }

        /// <summary>
        /// <p>Original price.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalCost")]
        public string OriginalCost{ get; set; }

        /// <summary>
        /// <p>Discounted price.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiscountCost")]
        public string DiscountCost{ get; set; }

        /// <summary>
        /// <p>Voucher expense.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoucherDecline")]
        public string VoucherDecline{ get; set; }

        /// <summary>
        /// <p>Tax.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tax")]
        public string Tax{ get; set; }

        /// <summary>
        /// <p>Total amount.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCost")]
        public string TotalCost{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BigDealId", this.BigDealId);
            this.SetParamSimple(map, prefix + "OrderId", this.OrderId);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "PayTime", this.PayTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "PayerUin", this.PayerUin);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "AdminUin", this.AdminUin);
            this.SetParamSimple(map, prefix + "OperatorUin", this.OperatorUin);
            this.SetParamSimple(map, prefix + "ProductCode", this.ProductCode);
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "SubProductCode", this.SubProductCode);
            this.SetParamSimple(map, prefix + "SubProductName", this.SubProductName);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamArrayObj(map, prefix + "ProductInfo.", this.ProductInfo);
            this.SetParamSimple(map, prefix + "TimeSpan", this.TimeSpan);
            this.SetParamSimple(map, prefix + "TimeUnit", this.TimeUnit);
            this.SetParamSimple(map, prefix + "Currency", this.Currency);
            this.SetParamSimple(map, prefix + "OriginalCost", this.OriginalCost);
            this.SetParamSimple(map, prefix + "DiscountCost", this.DiscountCost);
            this.SetParamSimple(map, prefix + "VoucherDecline", this.VoucherDecline);
            this.SetParamSimple(map, prefix + "Tax", this.Tax);
            this.SetParamSimple(map, prefix + "TotalCost", this.TotalCost);
        }
    }
}

