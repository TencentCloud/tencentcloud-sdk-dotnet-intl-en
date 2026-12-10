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

namespace TencentCloud.Billing.V20180709.Models
{
    using System.Collections.Generic;

    public class ConsumptionResourceSummaryDataItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Resource ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// Resource name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceName")]
        public string ResourceName{ get; set; }

        /// <summary>
        /// Discounted total price
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealTotalCost")]
        public string RealTotalCost{ get; set; }

        /// <summary>
        /// Cash expenditure
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CashPayAmount")]
        public string CashPayAmount{ get; set; }

        /// <summary>
        /// Project ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// Project name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectName")]
        public string ProjectName{ get; set; }

        /// <summary>
        /// Region ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionId")]
        public string RegionId{ get; set; }

        /// <summary>
        /// Region name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }

        /// <summary>
        /// Payment mode
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public string PayMode{ get; set; }

        /// <summary>
        /// Payment mode name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayModeName")]
        public string PayModeName{ get; set; }

        /// <summary>
        /// Product name code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessCode")]
        public string BusinessCode{ get; set; }

        /// <summary>
        /// Product name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessCodeName")]
        public string BusinessCodeName{ get; set; }

        /// <summary>
        /// Consumption type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumptionTypeName")]
        public string ConsumptionTypeName{ get; set; }

        /// <summary>
        /// Original price
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealCost")]
        public string RealCost{ get; set; }

        /// <summary>
        /// Fee start time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FeeBeginTime")]
        public string FeeBeginTime{ get; set; }

        /// <summary>
        /// End time of fees
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FeeEndTime")]
        public string FeeEndTime{ get; set; }

        /// <summary>
        /// Days
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayDiff")]
        public string DayDiff{ get; set; }

        /// <summary>
        /// Daily consumption
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DailyTotalCost")]
        public string DailyTotalCost{ get; set; }

        /// <summary>
        /// Order ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderId")]
        public string OrderId{ get; set; }

        /// <summary>
        /// Voucher
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoucherPayAmount")]
        public string VoucherPayAmount{ get; set; }

        /// <summary>
        /// Bonus
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncentivePayAmount")]
        public string IncentivePayAmount{ get; set; }

        /// <summary>
        /// Royalty amount
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransferPayAmount")]
        public string TransferPayAmount{ get; set; }

        /// <summary>
        /// Tax
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tax")]
        public string Tax{ get; set; }

        /// <summary>
        /// tax rate
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaxRate")]
        public string TaxRate{ get; set; }

        /// <summary>
        /// Cash payment (pre-tax)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AmountBeforeTax")]
        public string AmountBeforeTax{ get; set; }

        /// <summary>
        /// Payer UIN: Account ID of the payer, which is the unique account identifier for the user in Tencent Cloud.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayerUin")]
        public string PayerUin{ get; set; }

        /// <summary>
        /// User UIN: Account ID of the actual resource user
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// Operator UIN: Operator account ID (ID of the operator who places orders for prepaid resources or activates postpaid resource account, or role ID).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperateUin")]
        public string OperateUin{ get; set; }

        /// <summary>
        /// Subproduct code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductCode")]
        public string ProductCode{ get; set; }

        /// <summary>
        /// Subproduct name: Product subdivision type purchased by the user, such as Cloud Virtual Machine (CVM)-Standard Type S1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductCodeName")]
        public string ProductCodeName{ get; set; }

        /// <summary>
        /// Region type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionType")]
        public string RegionType{ get; set; }

        /// <summary>
        /// Region type name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionTypeName")]
        public string RegionTypeName{ get; set; }

        /// <summary>
        /// Extension Field 1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extend1")]
        public string Extend1{ get; set; }

        /// <summary>
        /// Extension Field 2
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extend2")]
        public string Extend2{ get; set; }

        /// <summary>
        /// Extension Field 3
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extend3")]
        public string Extend3{ get; set; }

        /// <summary>
        /// Extension Field 4
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extend4")]
        public string Extend4{ get; set; }

        /// <summary>
        /// Extension Field 5
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extend5")]
        public string Extend5{ get; set; }

        /// <summary>
        /// Instance type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// Instance Type Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTypeName")]
        public string InstanceTypeName{ get; set; }

        /// <summary>
        /// Deduction time: Deduction time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayTime")]
        public string PayTime{ get; set; }

        /// <summary>
        /// Availability zone: The availability zone where the resource is located, such as Guangzhou Zone 3.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneName")]
        public string ZoneName{ get; set; }

        /// <summary>
        /// Describing Configurations
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentConfig")]
        public string ComponentConfig{ get; set; }

        /// <summary>
        /// Tag information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ResourceName", this.ResourceName);
            this.SetParamSimple(map, prefix + "RealTotalCost", this.RealTotalCost);
            this.SetParamSimple(map, prefix + "CashPayAmount", this.CashPayAmount);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "ProjectName", this.ProjectName);
            this.SetParamSimple(map, prefix + "RegionId", this.RegionId);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "PayModeName", this.PayModeName);
            this.SetParamSimple(map, prefix + "BusinessCode", this.BusinessCode);
            this.SetParamSimple(map, prefix + "BusinessCodeName", this.BusinessCodeName);
            this.SetParamSimple(map, prefix + "ConsumptionTypeName", this.ConsumptionTypeName);
            this.SetParamSimple(map, prefix + "RealCost", this.RealCost);
            this.SetParamSimple(map, prefix + "FeeBeginTime", this.FeeBeginTime);
            this.SetParamSimple(map, prefix + "FeeEndTime", this.FeeEndTime);
            this.SetParamSimple(map, prefix + "DayDiff", this.DayDiff);
            this.SetParamSimple(map, prefix + "DailyTotalCost", this.DailyTotalCost);
            this.SetParamSimple(map, prefix + "OrderId", this.OrderId);
            this.SetParamSimple(map, prefix + "VoucherPayAmount", this.VoucherPayAmount);
            this.SetParamSimple(map, prefix + "IncentivePayAmount", this.IncentivePayAmount);
            this.SetParamSimple(map, prefix + "TransferPayAmount", this.TransferPayAmount);
            this.SetParamSimple(map, prefix + "Tax", this.Tax);
            this.SetParamSimple(map, prefix + "TaxRate", this.TaxRate);
            this.SetParamSimple(map, prefix + "AmountBeforeTax", this.AmountBeforeTax);
            this.SetParamSimple(map, prefix + "PayerUin", this.PayerUin);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "OperateUin", this.OperateUin);
            this.SetParamSimple(map, prefix + "ProductCode", this.ProductCode);
            this.SetParamSimple(map, prefix + "ProductCodeName", this.ProductCodeName);
            this.SetParamSimple(map, prefix + "RegionType", this.RegionType);
            this.SetParamSimple(map, prefix + "RegionTypeName", this.RegionTypeName);
            this.SetParamSimple(map, prefix + "Extend1", this.Extend1);
            this.SetParamSimple(map, prefix + "Extend2", this.Extend2);
            this.SetParamSimple(map, prefix + "Extend3", this.Extend3);
            this.SetParamSimple(map, prefix + "Extend4", this.Extend4);
            this.SetParamSimple(map, prefix + "Extend5", this.Extend5);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "InstanceTypeName", this.InstanceTypeName);
            this.SetParamSimple(map, prefix + "PayTime", this.PayTime);
            this.SetParamSimple(map, prefix + "ZoneName", this.ZoneName);
            this.SetParamSimple(map, prefix + "ComponentConfig", this.ComponentConfig);
            this.SetParamSimple(map, prefix + "Tags", this.Tags);
        }
    }
}

