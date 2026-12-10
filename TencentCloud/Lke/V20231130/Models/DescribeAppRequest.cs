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

namespace TencentCloud.Lke.V20231130.Models
{
    using System.Collections.Generic;

    public class DescribeAppRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Application ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppBizId")]
        public string AppBizId{ get; set; }

        /// <summary>
        /// Application type; knowledge_qa - knowledge Q&A management; summary - knowledge summary; classifys - knowledge label extraction.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppType")]
        public string AppType{ get; set; }

        /// <summary>
        /// Whether it is the configuration after release.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsRelease")]
        public bool? IsRelease{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppBizId", this.AppBizId);
            this.SetParamSimple(map, prefix + "AppType", this.AppType);
            this.SetParamSimple(map, prefix + "IsRelease", this.IsRelease);
        }
    }
}

