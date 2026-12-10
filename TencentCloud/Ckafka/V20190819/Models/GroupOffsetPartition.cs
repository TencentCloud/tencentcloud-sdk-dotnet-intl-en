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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class GroupOffsetPartition : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Topic `partitionId`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Partition")]
        public long? Partition{ get; set; }

        /// <summary>
        /// Offset position submitted by consumer
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// Supports consumers to submit messages with imported metadata for other purposes, currently an empty string.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metadata")]
        public string Metadata{ get; set; }

        /// <summary>
        /// Error code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorCode")]
        public long? ErrorCode{ get; set; }

        /// <summary>
        /// Latest offset of current partition
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogEndOffset")]
        public long? LogEndOffset{ get; set; }

        /// <summary>
        /// Number of unconsumed messages
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Lag")]
        public long? Lag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Partition", this.Partition);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Metadata", this.Metadata);
            this.SetParamSimple(map, prefix + "ErrorCode", this.ErrorCode);
            this.SetParamSimple(map, prefix + "LogEndOffset", this.LogEndOffset);
            this.SetParamSimple(map, prefix + "Lag", this.Lag);
        }
    }
}

