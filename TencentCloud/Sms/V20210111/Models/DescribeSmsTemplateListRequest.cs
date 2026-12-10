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

namespace TencentCloud.Sms.V20210111.Models
{
    using System.Collections.Generic;

    public class DescribeSmsTemplateListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Whether it is Global SMS:
        /// 0: Mainland China SMS.
        /// 1: Global SMS.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("International")]
        public ulong? International{ get; set; }

        /// <summary>
        /// Array of template IDs. If the array is empty, the template list information will be queried by default. You need to use the `Limit` and `Offset` fields to set the query range.
        /// <dx-alert infotype="notice" title="Note">The max array length is 100 by default.</dx-alert>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateIdSet")]
        public ulong?[] TemplateIdSet{ get; set; }

        /// <summary>
        /// Upper limit. Maximum value: 100.
        /// Note: it is 0 by default and is enabled when `TemplateIdSet` is empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Offset.
        /// Note: it is 0 by default and is enabled when `TemplateIdSet` is empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "International", this.International);
            this.SetParamArraySimple(map, prefix + "TemplateIdSet.", this.TemplateIdSet);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
        }
    }
}

