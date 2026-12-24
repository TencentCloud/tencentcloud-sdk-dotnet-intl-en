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

    public class LogAnalysisDeliveryConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Product name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// <p>Log category.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogCategory")]
        public string LogCategory{ get; set; }

        /// <summary>
        /// <p>Delivery switch. 1: Enabled. 0: Disabled.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public long? Switch{ get; set; }

        /// <summary>
        /// <p>topic name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicName")]
        public string TopicName{ get; set; }

        /// <summary>
        /// <p>Instance ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>Log subcategory.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogSubCategory")]
        public string[] LogSubCategory{ get; set; }

        /// <summary>
        /// <p>Whether to include all categories.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAllSubCategory")]
        public long? IsAllSubCategory{ get; set; }

        /// <summary>
        /// <p>Log topic ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// <p>Region.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>Log name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogsetName")]
        public string LogsetName{ get; set; }

        /// <summary>
        /// <p>Logset ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogsetId")]
        public string LogsetId{ get; set; }

        /// <summary>
        /// <p>List of source account UINs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string[] Uin{ get; set; }

        /// <summary>
        /// <p>Member IDs corresponding to the delivery configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>Delivery status. 1: Normal. 2: With errors. 3: Failed.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliveryStatus")]
        public long? DeliveryStatus{ get; set; }

        /// <summary>
        /// <p>Error information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorInfo")]
        public string ErrorInfo{ get; set; }

        /// <summary>
        /// <p>Last update time (read-only field).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>List of source account AppIDs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string[] AppId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamSimple(map, prefix + "LogCategory", this.LogCategory);
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamSimple(map, prefix + "TopicName", this.TopicName);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArraySimple(map, prefix + "LogSubCategory.", this.LogSubCategory);
            this.SetParamSimple(map, prefix + "IsAllSubCategory", this.IsAllSubCategory);
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "LogsetName", this.LogsetName);
            this.SetParamSimple(map, prefix + "LogsetId", this.LogsetId);
            this.SetParamArraySimple(map, prefix + "Uin.", this.Uin);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamSimple(map, prefix + "DeliveryStatus", this.DeliveryStatus);
            this.SetParamSimple(map, prefix + "ErrorInfo", this.ErrorInfo);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamArraySimple(map, prefix + "AppId.", this.AppId);
        }
    }
}

