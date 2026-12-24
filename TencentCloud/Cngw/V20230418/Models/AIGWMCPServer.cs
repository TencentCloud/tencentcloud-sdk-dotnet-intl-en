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

    public class AIGWMCPServer : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>MCP Server ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerId")]
        public string ServerId{ get; set; }

        /// <summary>
        /// <p>MCP Server name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>MCP Server type. Valid values: MCP/Rest2MCP.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerType")]
        public string ServerType{ get; set; }

        /// <summary>
        /// <p>Protocol type. Valid values: StreamableHttp.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Transport")]
        public string Transport{ get; set; }

        /// <summary>
        /// <p>Backend type.</p><p>Enumeration values:</p><ul><li>MCPRegistry: MCP registry</li><li>Registry: Common registry</li><li>HostIP: Domain name or ip</li><li>VirtualMCPServer: Virtual MCP server</li><li>DNS: Private domain name</li><li>Kubernetes: Kubernetes service</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamType")]
        public string UpstreamType{ get; set; }

        /// <summary>
        /// <p>Display name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// <p>Endpoint provided by MCP to clients.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MCPEndpoint")]
        public string MCPEndpoint{ get; set; }

        /// <summary>
        /// <p>Registry source information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamInfo")]
        public AIGWMCPUpstreamInfoDetail UpstreamInfo{ get; set; }

        /// <summary>
        /// <p>Session configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionConfig")]
        public AIGWMCPSessionConfig SessionConfig{ get; set; }

        /// <summary>
        /// <p>Timeout period, in milliseconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public ulong? Timeout{ get; set; }

        /// <summary>
        /// <p>Number of retries after failure.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetryCount")]
        public ulong? RetryCount{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Update time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>Description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Running status.</p><p>Enumeration values:</p><ul><li>Online: Online</li><li>Offline: Offline</li><li>Error: Error</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Whether to enable health check.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableHealthCheck")]
        public bool? EnableHealthCheck{ get; set; }

        /// <summary>
        /// <p>Health check configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheck")]
        public AIGWHealthCheckSetting HealthCheck{ get; set; }

        /// <summary>
        /// <p>Limit on the number of tools in a Tool group.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolCountLimit")]
        public ulong? ToolCountLimit{ get; set; }

        /// <summary>
        /// <p>Policy for handling tool naming conflicts within a Tool group.</p><p>Enumeration values:</p><ul><li>AutoPrefix: Auto prefix</li><li>Reject: Reject</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConflictStrategy")]
        public string ConflictStrategy{ get; set; }

        /// <summary>
        /// <p>MCP market publishing status.</p><p>Enumeration values:</p><ul><li>None: Unpublished</li><li>Published: Published</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MarketStatus")]
        public string MarketStatus{ get; set; }

        /// <summary>
        /// <p>Whether to enable the feature of retaining the original Host.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreserveHost")]
        public bool? PreserveHost{ get; set; }

        /// <summary>
        /// <p>Log collection configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogConfig")]
        public AIGWLogConfig LogConfig{ get; set; }

        /// <summary>
        /// <p>Service-level parameter rewriting rule.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamRewriteConfig")]
        public AIGWMCPServerParamRewriteConfig ParamRewriteConfig{ get; set; }

        /// <summary>
        /// <p>Gateway signature verification configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayVerifyConfig")]
        public AIGWGatewayVerifyConfig GatewayVerifyConfig{ get; set; }

        /// <summary>
        /// <p>Response format of the Rest2MCP service.</p><p>Enumeration values:</p><ul><li>application/json: json format</li><li>text/event-stream: Streaming transmission</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseContentType")]
        public string ResponseContentType{ get; set; }

        /// <summary>
        /// <p>Database mapping configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MappingConfig")]
        public AIGWDBMappingConfig MappingConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServerId", this.ServerId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ServerType", this.ServerType);
            this.SetParamSimple(map, prefix + "Transport", this.Transport);
            this.SetParamSimple(map, prefix + "UpstreamType", this.UpstreamType);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "MCPEndpoint", this.MCPEndpoint);
            this.SetParamObj(map, prefix + "UpstreamInfo.", this.UpstreamInfo);
            this.SetParamObj(map, prefix + "SessionConfig.", this.SessionConfig);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "RetryCount", this.RetryCount);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "EnableHealthCheck", this.EnableHealthCheck);
            this.SetParamObj(map, prefix + "HealthCheck.", this.HealthCheck);
            this.SetParamSimple(map, prefix + "ToolCountLimit", this.ToolCountLimit);
            this.SetParamSimple(map, prefix + "ConflictStrategy", this.ConflictStrategy);
            this.SetParamSimple(map, prefix + "MarketStatus", this.MarketStatus);
            this.SetParamSimple(map, prefix + "PreserveHost", this.PreserveHost);
            this.SetParamObj(map, prefix + "LogConfig.", this.LogConfig);
            this.SetParamObj(map, prefix + "ParamRewriteConfig.", this.ParamRewriteConfig);
            this.SetParamObj(map, prefix + "GatewayVerifyConfig.", this.GatewayVerifyConfig);
            this.SetParamSimple(map, prefix + "ResponseContentType", this.ResponseContentType);
            this.SetParamObj(map, prefix + "MappingConfig.", this.MappingConfig);
        }
    }
}

