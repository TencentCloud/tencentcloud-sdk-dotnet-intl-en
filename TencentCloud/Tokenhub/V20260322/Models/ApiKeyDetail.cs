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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class ApiKeyDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// API Key ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKeyId")]
        public string ApiKeyId{ get; set; }

        /// <summary>
        /// Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// API key value. The API returns a masked value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKey")]
        public string ApiKey{ get; set; }

        /// <summary>
        /// Remarks.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// Platform type. Currently supported value: maas
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Platform")]
        public string Platform{ get; set; }

        /// <summary>
        /// Root account.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Sub-account.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUin")]
        public string SubUin{ get; set; }

        /// <summary>
        /// Status. Valid values: enable, disable.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Binding type. Valid values: all (all models and services), model_all_endpoint_custom (all models + custom services), model_custom_endpoint_all (custom models + all services), model_custom_endpoint_custom (custom models + custom services).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindType")]
        public string BindType{ get; set; }

        /// <summary>
        /// Creation time. Format: YYYY-MM-DD HH:mm:ss.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Update time. Format: YYYY-MM-DD HH:mm:ss.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// Application ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// Whether it is editable. true means editable, false means non-editable.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Editable")]
        public bool? Editable{ get; set; }

        /// <summary>
        /// List of bound resources. Distinguishes between endpoint and model types.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindingItems")]
        public BindingItem[] BindingItems{ get; set; }

        /// <summary>
        /// IP allowlist. IPv4 and CIDR formats are supported. An empty array indicates no IP restriction.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpWhitelist")]
        public string[] IpWhitelist{ get; set; }

        /// <summary>
        /// When Platform is maas, this field is empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public string Creator{ get; set; }

        /// <summary>
        /// Token quota information in multiple dimensions. This field is not returned if no quota is configured.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaSet")]
        public QuotaInfo[] QuotaSet{ get; set; }

        /// <summary>
        /// Token quota status. An empty string means no quota package is configured. `active` means configured and currently available. `inactive` means configured but quota exhausted.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaStatus")]
        public string QuotaStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApiKeyId", this.ApiKeyId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ApiKey", this.ApiKey);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "Platform", this.Platform);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "SubUin", this.SubUin);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "BindType", this.BindType);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Editable", this.Editable);
            this.SetParamArrayObj(map, prefix + "BindingItems.", this.BindingItems);
            this.SetParamArraySimple(map, prefix + "IpWhitelist.", this.IpWhitelist);
            this.SetParamSimple(map, prefix + "Creator", this.Creator);
            this.SetParamArrayObj(map, prefix + "QuotaSet.", this.QuotaSet);
            this.SetParamSimple(map, prefix + "QuotaStatus", this.QuotaStatus);
        }
    }
}

