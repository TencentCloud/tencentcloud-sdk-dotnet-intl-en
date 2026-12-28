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

    public class ClusterDefendQuotaPool : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Indicates whether there is a valid order. true indicates that there is a valid order (including normal, isolated, and trial orders). false indicates that there is no valid order, in which case the other numeric fields are 0 and SharedAppList is an empty array.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasOrder")]
        public bool? HasOrder{ get; set; }

        /// <summary>
        /// Indicates whether the quota comes from a trial order. true indicates that the order is in trial, in which case the quota cannot be shared or directly scaled out, and will expire after the trial period.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsTrial")]
        public bool? IsTrial{ get; set; }

        /// <summary>
        /// Indicates whether elastic scale-out is enabled for the quota pool order, regardless of the billing mode. For the host pool, this field reflects the order's general automatic scale-out switch (enabled when either the prepaid automatic additional purchase mode or the postpaid elastic mode is enabled). For the container pool, this field reflects the container elastic scale-out switch. true indicates that elastic scale-out is enabled for the order. false indicates that it is not enabled, and is also returned when there is no valid order. This field only reflects the order switch. Whether the excess quota can continue to be used and whether it is billed on a pay-as-you-go basis also depends on the order status, expiration time, and activation of postpaid resources, which are determined by the quota validation and billing process when protection is enabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElasticEnabled")]
        public bool? ElasticEnabled{ get; set; }

        /// <summary>
        /// AppID of the order account. 0 when there is no valid order.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAppID")]
        public long? OwnerAppID{ get; set; }

        /// <summary>
        /// UIN of the order account. Empty string when there is no valid order.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// Nickname of the order account. Empty string when there is no valid order.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerNickName")]
        public string OwnerNickName{ get; set; }

        /// <summary>
        /// Indicates whether the quota can be directly scaled out. true indicates that the current logged-in account is the order account and the order is not a trial order. false indicates that scale-out must be performed from the order account, or that a trial order must be converted to a standard order first.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanExpand")]
        public bool? CanExpand{ get; set; }

        /// <summary>
        /// Purchase quantity. The unit is license for the host flagship edition, and core for container protection cores.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

        /// <summary>
        /// Usage, which is the total usage of the order account and all shared accounts. For the host flagship edition, it is the number of bound licenses, in the unit of license. For container protection cores, it is the sum of billable cores of clusters with protection enabled (rounded up), in the unit of core.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Used")]
        public long? Used{ get; set; }

        /// <summary>
        /// Remaining quantity, which equals the purchase quantity minus the usage, with a minimum value of 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remain")]
        public long? Remain{ get; set; }

        /// <summary>
        /// List of shared accounts, excluding the order account, with no duplicates. Empty array when there are no shared accounts or no valid order.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedAppList")]
        public ClusterDefendQuotaShareApp[] SharedAppList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HasOrder", this.HasOrder);
            this.SetParamSimple(map, prefix + "IsTrial", this.IsTrial);
            this.SetParamSimple(map, prefix + "ElasticEnabled", this.ElasticEnabled);
            this.SetParamSimple(map, prefix + "OwnerAppID", this.OwnerAppID);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "OwnerNickName", this.OwnerNickName);
            this.SetParamSimple(map, prefix + "CanExpand", this.CanExpand);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "Used", this.Used);
            this.SetParamSimple(map, prefix + "Remain", this.Remain);
            this.SetParamArrayObj(map, prefix + "SharedAppList.", this.SharedAppList);
        }
    }
}

