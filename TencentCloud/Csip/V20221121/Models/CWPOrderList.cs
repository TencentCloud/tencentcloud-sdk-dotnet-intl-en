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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class CWPOrderList : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Associated product p_</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductCode")]
        public string ProductCode{ get; set; }

        /// <summary>
        /// <p>Subproduct sp_</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubProductCode")]
        public string SubProductCode{ get; set; }

        /// <summary>
        /// <p>Billing item Layer-4 sv_</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InquireKey")]
        public string InquireKey{ get; set; }

        /// <summary>
        /// <p>Resource purchase quantity</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InquireNum")]
        public ulong? InquireNum{ get; set; }

        /// <summary>
        /// <p>Resource usage</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedNum")]
        public ulong? UsedNum{ get; set; }

        /// <summary>
        /// <p>Cloud tag</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagList")]
        public Tags[] TagList{ get; set; }

        /// <summary>
        /// <p>Order status: 1 normal, 2 isolated, 3 terminated</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>Order start time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeginTime")]
        public string BeginTime{ get; set; }

        /// <summary>
        /// <p>Order end time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>Project ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectID")]
        public ulong? ProjectID{ get; set; }

        /// <summary>
        /// <p>Resource alias</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// <p>Resource ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>Auto-renewal label 0: no automatic renewal by default (key accounts renew automatically). 1: auto-renewal. 2: manually set not to automatically renew (key accounts do not renew automatically).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenewFlag")]
        public ulong? AutoRenewFlag{ get; set; }

        /// <summary>
        /// <p>Resource type.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public ulong? SourceType{ get; set; }

        /// <summary>
        /// <p>Billing mode. 0: postpaid. 1: prepaid (annual/monthly subscription)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public ulong? PayMode{ get; set; }

        /// <summary>
        /// <p>Region ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionID")]
        public ulong? RegionID{ get; set; }

        /// <summary>
        /// <p>AZ ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneID")]
        public ulong? ZoneID{ get; set; }

        /// <summary>
        /// <p>Current sub-order number</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DealName")]
        public string DealName{ get; set; }

        /// <summary>
        /// <p>Additional parameters for orders</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraParam")]
        public CWPOrderExtraParam ExtraParam{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProductCode", this.ProductCode);
            this.SetParamSimple(map, prefix + "SubProductCode", this.SubProductCode);
            this.SetParamSimple(map, prefix + "InquireKey", this.InquireKey);
            this.SetParamSimple(map, prefix + "InquireNum", this.InquireNum);
            this.SetParamSimple(map, prefix + "UsedNum", this.UsedNum);
            this.SetParamArrayObj(map, prefix + "TagList.", this.TagList);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "BeginTime", this.BeginTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "ProjectID", this.ProjectID);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "AutoRenewFlag", this.AutoRenewFlag);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "RegionID", this.RegionID);
            this.SetParamSimple(map, prefix + "ZoneID", this.ZoneID);
            this.SetParamSimple(map, prefix + "DealName", this.DealName);
            this.SetParamObj(map, prefix + "ExtraParam.", this.ExtraParam);
        }
    }
}

