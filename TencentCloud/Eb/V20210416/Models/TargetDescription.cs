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

namespace TencentCloud.Eb.V20210416.Models
{
    using System.Collections.Generic;

    public class TargetDescription : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Six-Segment QCS resource description. For more information, see [Resource Description Method](https://intl.cloud.tencent.com/document/product/598/10606?from_cn_redirect=1)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceDescription")]
        public string ResourceDescription{ get; set; }

        /// <summary>
        /// SCF parameter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SCFParams")]
        public SCFParams SCFParams{ get; set; }

        /// <summary>
        /// CKafka parameters
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CkafkaTargetParams")]
        public CkafkaTargetParams CkafkaTargetParams{ get; set; }

        /// <summary>
        /// ElasticSearch parameters
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ESTargetParams")]
        public ESTargetParams ESTargetParams{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceDescription", this.ResourceDescription);
            this.SetParamObj(map, prefix + "SCFParams.", this.SCFParams);
            this.SetParamObj(map, prefix + "CkafkaTargetParams.", this.CkafkaTargetParams);
            this.SetParamObj(map, prefix + "ESTargetParams.", this.ESTargetParams);
        }
    }
}

