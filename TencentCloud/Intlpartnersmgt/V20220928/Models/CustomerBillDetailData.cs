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

    public class CustomerBillDetailData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Distributor account.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayerAccountId")]
        public long? PayerAccountId{ get; set; }

        /// <summary>
        /// Sub-Customer account.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAccountId")]
        public long? OwnerAccountId{ get; set; }

        /// <summary>
        /// Operator account.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperatorAccountId")]
        public long? OperatorAccountId{ get; set; }

        /// <summary>
        /// Product name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// Billing mode
        /// .
        /// yearly/monthly subscription.
        /// Pay-As-You-Go resources.
        /// Standard ri reserved instances.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingMode")]
        public string BillingMode{ get; set; }

        /// <summary>
        /// Project name.
        /// .
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectName")]
        public string ProjectName{ get; set; }

        /// <summary>
        /// Resource region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// Resource availability zone.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailabilityZone")]
        public string AvailabilityZone{ get; set; }

        /// <summary>
        /// Instance id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Instance name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// Sub-Product name
        /// .
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubProductName")]
        public string SubProductName{ get; set; }

        /// <summary>
        /// Settlement type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransactionType")]
        public string TransactionType{ get; set; }

        /// <summary>
        /// Transaction flow id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransactionId")]
        public string TransactionId{ get; set; }

        /// <summary>
        /// Settlement time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransactionTime")]
        public string TransactionTime{ get; set; }

        /// <summary>
        /// Resource start time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsageStartTime")]
        public string UsageStartTime{ get; set; }

        /// <summary>
        /// Resource end time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsageEndTime")]
        public string UsageEndTime{ get; set; }

        /// <summary>
        /// Component.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentType")]
        public string ComponentType{ get; set; }

        /// <summary>
        /// Component name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentName")]
        public string ComponentName{ get; set; }

        /// <summary>
        /// Component list price.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentListPrice")]
        public string ComponentListPrice{ get; set; }

        /// <summary>
        /// Price unit.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentPriceMeasurementUnit")]
        public string ComponentPriceMeasurementUnit{ get; set; }

        /// <summary>
        /// Component usage.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentUsage")]
        public string ComponentUsage{ get; set; }

        /// <summary>
        /// Component usage unit.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentUsageUnit")]
        public string ComponentUsageUnit{ get; set; }

        /// <summary>
        /// Resource usage duration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsageDuration")]
        public string UsageDuration{ get; set; }

        /// <summary>
        /// duration unit.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DurationUnit")]
        public string DurationUnit{ get; set; }

        /// <summary>
        /// Total original price.
        /// Original cost = component list price * component usage * usage duration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalCost")]
        public string OriginalCost{ get; set; }

        /// <summary>
        /// Currency.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Currency")]
        public string Currency{ get; set; }

        /// <summary>
        /// = Total Amount After Discount - Voucher Deduction
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCost")]
        public string TotalCost{ get; set; }

        /// <summary>
        /// Id identifier.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Tag information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagInfo[] Tags{ get; set; }

        /// <summary>
        /// Product code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessCode")]
        public string BusinessCode{ get; set; }

        /// <summary>
        /// Subproduct code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductCode")]
        public string ProductCode{ get; set; }

        /// <summary>
        /// Component type code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentCode")]
        public string ComponentCode{ get; set; }

        /// <summary>
        /// Component code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemCode")]
        public string ItemCode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PayerAccountId", this.PayerAccountId);
            this.SetParamSimple(map, prefix + "OwnerAccountId", this.OwnerAccountId);
            this.SetParamSimple(map, prefix + "OperatorAccountId", this.OperatorAccountId);
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "BillingMode", this.BillingMode);
            this.SetParamSimple(map, prefix + "ProjectName", this.ProjectName);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "AvailabilityZone", this.AvailabilityZone);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "SubProductName", this.SubProductName);
            this.SetParamSimple(map, prefix + "TransactionType", this.TransactionType);
            this.SetParamSimple(map, prefix + "TransactionId", this.TransactionId);
            this.SetParamSimple(map, prefix + "TransactionTime", this.TransactionTime);
            this.SetParamSimple(map, prefix + "UsageStartTime", this.UsageStartTime);
            this.SetParamSimple(map, prefix + "UsageEndTime", this.UsageEndTime);
            this.SetParamSimple(map, prefix + "ComponentType", this.ComponentType);
            this.SetParamSimple(map, prefix + "ComponentName", this.ComponentName);
            this.SetParamSimple(map, prefix + "ComponentListPrice", this.ComponentListPrice);
            this.SetParamSimple(map, prefix + "ComponentPriceMeasurementUnit", this.ComponentPriceMeasurementUnit);
            this.SetParamSimple(map, prefix + "ComponentUsage", this.ComponentUsage);
            this.SetParamSimple(map, prefix + "ComponentUsageUnit", this.ComponentUsageUnit);
            this.SetParamSimple(map, prefix + "UsageDuration", this.UsageDuration);
            this.SetParamSimple(map, prefix + "DurationUnit", this.DurationUnit);
            this.SetParamSimple(map, prefix + "OriginalCost", this.OriginalCost);
            this.SetParamSimple(map, prefix + "Currency", this.Currency);
            this.SetParamSimple(map, prefix + "TotalCost", this.TotalCost);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "BusinessCode", this.BusinessCode);
            this.SetParamSimple(map, prefix + "ProductCode", this.ProductCode);
            this.SetParamSimple(map, prefix + "ComponentCode", this.ComponentCode);
            this.SetParamSimple(map, prefix + "ItemCode", this.ItemCode);
        }
    }
}

