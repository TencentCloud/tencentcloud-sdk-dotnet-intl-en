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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class KongUpstreamInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Load balancing algorithm. Default value: round-robin. Other supported values: least-connections and consisten_hashing.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Algorithm")]
        public string Algorithm{ get; set; }

        /// <summary>
        /// Port of the CVM AS group.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScalingCvmPort")]
        public ulong? AutoScalingCvmPort{ get; set; }

        /// <summary>
        /// ID of the CVM AS group.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScalingGroupID")]
        public string AutoScalingGroupID{ get; set; }

        /// <summary>
        /// Lifecycle hook status of the CVM AS group.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScalingHookStatus")]
        public string AutoScalingHookStatus{ get; set; }

        /// <summary>
        /// Status of the CVM TAT command used by the CVM AS group.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScalingTatCmdStatus")]
        public string AutoScalingTatCmdStatus{ get; set; }

        /// <summary>
        /// upstream health status. Valid values: HEALTHY, UNHEALTHY, HEALTHCHECKS_OFF, and NONE.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthStatus")]
        public string HealthStatus{ get; set; }

        /// <summary>
        /// IP or domain name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string Host{ get; set; }

        /// <summary>
        /// Namespace.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// Port.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public long? Port{ get; set; }

        /// <summary>
        /// Exact type of the service source. Pass in the type when creating a service source.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealSourceType")]
        public string RealSourceType{ get; set; }

        /// <summary>
        /// Indicates whether CAM authentication is enabled for SCF. If this parameter is not specified, CAM authentication is enabled by default (true).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfCamAuthEnable")]
        public bool? ScfCamAuthEnable{ get; set; }

        /// <summary>
        /// Indicates whether Base64 encoding is enabled for SCF. The default value is false.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfIsBase64Encoded")]
        public bool? ScfIsBase64Encoded{ get; set; }

        /// <summary>
        /// Indicates whether response integration is enabled for SCF. The default value is false.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfIsIntegratedResponse")]
        public bool? ScfIsIntegratedResponse{ get; set; }

        /// <summary>
        /// SCF function name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfLambdaName")]
        public string ScfLambdaName{ get; set; }

        /// <summary>
        /// SCF function version.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfLambdaQualifier")]
        public string ScfLambdaQualifier{ get; set; }

        /// <summary>
        /// SCF function namespace.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfNamespace")]
        public string ScfNamespace{ get; set; }

        /// <summary>
        /// SCF function type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScfType")]
        public string ScfType{ get; set; }

        /// <summary>
        /// Name of the service in the registry or Kubernetes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// Cold start time, in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlowStart")]
        public long? SlowStart{ get; set; }

        /// <summary>
        /// Service source ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceID")]
        public string SourceID{ get; set; }

        /// <summary>
        /// Name of the service source.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceName")]
        public string SourceName{ get; set; }

        /// <summary>
        /// Service source type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public string SourceType{ get; set; }

        /// <summary>
        /// Provided when the service backend type is IPList.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Targets")]
        public KongTarget[] Targets{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Algorithm", this.Algorithm);
            this.SetParamSimple(map, prefix + "AutoScalingCvmPort", this.AutoScalingCvmPort);
            this.SetParamSimple(map, prefix + "AutoScalingGroupID", this.AutoScalingGroupID);
            this.SetParamSimple(map, prefix + "AutoScalingHookStatus", this.AutoScalingHookStatus);
            this.SetParamSimple(map, prefix + "AutoScalingTatCmdStatus", this.AutoScalingTatCmdStatus);
            this.SetParamSimple(map, prefix + "HealthStatus", this.HealthStatus);
            this.SetParamSimple(map, prefix + "Host", this.Host);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "RealSourceType", this.RealSourceType);
            this.SetParamSimple(map, prefix + "ScfCamAuthEnable", this.ScfCamAuthEnable);
            this.SetParamSimple(map, prefix + "ScfIsBase64Encoded", this.ScfIsBase64Encoded);
            this.SetParamSimple(map, prefix + "ScfIsIntegratedResponse", this.ScfIsIntegratedResponse);
            this.SetParamSimple(map, prefix + "ScfLambdaName", this.ScfLambdaName);
            this.SetParamSimple(map, prefix + "ScfLambdaQualifier", this.ScfLambdaQualifier);
            this.SetParamSimple(map, prefix + "ScfNamespace", this.ScfNamespace);
            this.SetParamSimple(map, prefix + "ScfType", this.ScfType);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "SlowStart", this.SlowStart);
            this.SetParamSimple(map, prefix + "SourceID", this.SourceID);
            this.SetParamSimple(map, prefix + "SourceName", this.SourceName);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamArrayObj(map, prefix + "Targets.", this.Targets);
        }
    }
}

