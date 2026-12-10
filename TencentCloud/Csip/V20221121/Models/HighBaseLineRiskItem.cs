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

    public class HighBaseLineRiskItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cloud Account ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudAccountID")]
        public string CloudAccountID{ get; set; }

        /// <summary>
        /// Instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetID")]
        public string AssetID{ get; set; }

        /// <summary>
        /// Instance status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceStatus")]
        public string InstanceStatus{ get; set; }

        /// <summary>
        /// Instance name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// Risk name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskName")]
        public string RiskName{ get; set; }

        /// <summary>
        /// Risk classification
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskCategory")]
        public string RiskCategory{ get; set; }

        /// <summary>
        /// Risk level
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevel")]
        public string RiskLevel{ get; set; }

        /// <summary>
        /// Risk description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskDesc")]
        public string RiskDesc{ get; set; }

        /// <summary>
        /// Risk result
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskResult")]
        public string RiskResult{ get; set; }

        /// <summary>
        /// Fixing suggestion
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FixAdvice")]
        public string FixAdvice{ get; set; }

        /// <summary>
        /// Linux vulnerability
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskCategoryName")]
        public string RiskCategoryName{ get; set; }

        /// <summary>
        /// Risk level name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevelName")]
        public string RiskLevelName{ get; set; }

        /// <summary>
        /// Instance status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceStatusName")]
        public string InstanceStatusName{ get; set; }

        /// <summary>
        /// First detection time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Last discovery time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// Tenant ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public ulong? AppID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CloudAccountID", this.CloudAccountID);
            this.SetParamSimple(map, prefix + "AssetID", this.AssetID);
            this.SetParamSimple(map, prefix + "InstanceStatus", this.InstanceStatus);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "RiskName", this.RiskName);
            this.SetParamSimple(map, prefix + "RiskCategory", this.RiskCategory);
            this.SetParamSimple(map, prefix + "RiskLevel", this.RiskLevel);
            this.SetParamSimple(map, prefix + "RiskDesc", this.RiskDesc);
            this.SetParamSimple(map, prefix + "RiskResult", this.RiskResult);
            this.SetParamSimple(map, prefix + "FixAdvice", this.FixAdvice);
            this.SetParamSimple(map, prefix + "RiskCategoryName", this.RiskCategoryName);
            this.SetParamSimple(map, prefix + "RiskLevelName", this.RiskLevelName);
            this.SetParamSimple(map, prefix + "InstanceStatusName", this.InstanceStatusName);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
        }
    }
}

