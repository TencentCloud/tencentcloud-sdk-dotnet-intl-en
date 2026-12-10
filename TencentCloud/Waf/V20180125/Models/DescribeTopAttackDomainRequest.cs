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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class DescribeTopAttackDomainRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Query start time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FromTime")]
        public string FromTime{ get; set; }

        /// <summary>
        /// Query end time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToTime")]
        public string ToTime{ get; set; }

        /// <summary>
        /// Top N, selectable from 0-10. The default is 10.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public ulong? Count{ get; set; }

        /// <summary>
        /// Only two values are valid: sparta-waf, clb-waf. No filtering if not input.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Edition")]
        public string Edition{ get; set; }

        /// <summary>
        /// WAF instance ID. No filter will be carried out if it is not input.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FromTime", this.FromTime);
            this.SetParamSimple(map, prefix + "ToTime", this.ToTime);
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamSimple(map, prefix + "Edition", this.Edition);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
        }
    }
}

