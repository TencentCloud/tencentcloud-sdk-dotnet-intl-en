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

namespace TencentCloud.Gpm.V20200820.Models
{
    using System.Collections.Generic;

    public class RuleInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Rule name. It supports [a-zA-Z0-9-\.]*.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// Creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Rule description
        /// Note: this field may return `null`, indicating that no valid value is obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleDesc")]
        public string RuleDesc{ get; set; }

        /// <summary>
        /// Rule script
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleScript")]
        public string RuleScript{ get; set; }

        /// <summary>
        /// Tag
        /// Note: this field may return `null`, indicating that no valid value is obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public StringKV[] Tags{ get; set; }

        /// <summary>
        /// The associated match
        /// Note: this field may return `null`, indicating that no valid value is obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchCodeList")]
        public StringKV[] MatchCodeList{ get; set; }

        /// <summary>
        /// RuleCode
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleCode")]
        public string RuleCode{ get; set; }

        /// <summary>
        /// Region
        /// Note: this field may return `null`, indicating that no valid value is obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// User AppId
        /// Note: this field may return `null`, indicating that no valid value is obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// User UIN
        /// Note: this field may return `null`, indicating that no valid value is obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// User OwnerUin
        /// Note: this field may return `null`, indicating that no valid value is obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUin")]
        public string CreateUin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "RuleDesc", this.RuleDesc);
            this.SetParamSimple(map, prefix + "RuleScript", this.RuleScript);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamArrayObj(map, prefix + "MatchCodeList.", this.MatchCodeList);
            this.SetParamSimple(map, prefix + "RuleCode", this.RuleCode);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "CreateUin", this.CreateUin);
        }
    }
}

