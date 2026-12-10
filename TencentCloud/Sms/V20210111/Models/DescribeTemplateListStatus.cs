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

    public class DescribeTemplateListStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Template ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public ulong? TemplateId{ get; set; }

        /// <summary>
        /// Whether it is Global SMS. 0: Mainland China SMS; 1: Global SMS.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("International")]
        public ulong? International{ get; set; }

        /// <summary>
        /// Template application status. Valid values: 0: approved and effective; 1: under review; 2: approved but to be effective; -1: application rejected or failed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusCode")]
        public long? StatusCode{ get; set; }

        /// <summary>
        /// Review reply, i.e., response given by the reviewer, which is usually the reason for rejection.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReviewReply")]
        public string ReviewReply{ get; set; }

        /// <summary>
        /// Template name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// Application submission time in the format of UNIX timestamp in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// Template content.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateContent")]
        public string TemplateContent{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "International", this.International);
            this.SetParamSimple(map, prefix + "StatusCode", this.StatusCode);
            this.SetParamSimple(map, prefix + "ReviewReply", this.ReviewReply);
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "TemplateContent", this.TemplateContent);
        }
    }
}

