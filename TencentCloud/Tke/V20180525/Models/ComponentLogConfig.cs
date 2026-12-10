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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class ComponentLogConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Component name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Log level. for components that support dynamic adjustment, you can specify this parameter when enabling logs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogLevel")]
        public long? LogLevel{ get; set; }

        /// <summary>
        /// Logset ID. if not specified, auto-create.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogSetId")]
        public string LogSetId{ get; set; }

        /// <summary>
        /// Log topic ID. if not specified, auto-create.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// topic region. this parameter enables cross-region shipping of logs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicRegion")]
        public string TopicRegion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "LogLevel", this.LogLevel);
            this.SetParamSimple(map, prefix + "LogSetId", this.LogSetId);
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "TopicRegion", this.TopicRegion);
        }
    }
}

